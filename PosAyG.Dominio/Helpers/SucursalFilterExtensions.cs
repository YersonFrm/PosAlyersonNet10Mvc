using LinqKit;
using PosAyG.Dominio.Interfaz;
using System.Linq.Expressions;

namespace PosAyG.Dominio.Helpers;

public static class SucursalFilterExtensions
{
    /// <summary>
    /// Filtra un IQueryable según las sucursales asignadas al usuario en sesión,
    /// usando PredicateBuilder para construir condiciones OR explícitas
    /// (evita el bug de .Contains() con MySql.EntityFrameworkCore).
    /// Devuelve IQueryable para permitir seguir componiendo la consulta
    /// (Where, OrderBy, AplicarFiltroGenerico, etc.) antes de materializar.
    /// </summary>
    public static IQueryable<T> FiltrarPorSucursalesAsignadas<T>(
        this IQueryable<T> query,
        ISessionServicios session,
        Guid? sucursalIdOpt,
        Expression<Func<T, Guid>> selectorSucursalId)
        where T : class
    {
        if (session.IsSuperAdmin && !sucursalIdOpt.HasValue)
            return query;

        // ← Si se especificó una sucursal puntual, filtrar SOLO por esa
        //    (aplica incluso para SuperAdmin, si eligió una específica en el filtro)
        if (sucursalIdOpt.HasValue && sucursalIdOpt.Value != Guid.Empty)
        {
            var parametroUnico = selectorSucursalId.Parameters[0];
            var cuerpoUnico = Expression.Equal(selectorSucursalId.Body, Expression.Constant(sucursalIdOpt.Value));
            var lambdaUnico = Expression.Lambda<Func<T, bool>>(cuerpoUnico, parametroUnico);
            return query.Where(lambdaUnico);
        }

        // ← Sin sucursal puntual: filtrar por todas las asignadas (o todo si es SuperAdmin)
        if (session.IsSuperAdmin)
            return query;

        // EST MAL, POR QUE AUN TENIENDO VARIAS SUCURSALES ASIGNADAS, SI ESTE NO TIENE EL PERMISO DE PODER GESTIONAR SUCURSALES,
        // SOLO DEBERIA VER LA SUCURSAL SELECCIONADA

        var sucursalesAsignadas = session.ObtenerSucursalesIdAsignadas();

        if (!sucursalesAsignadas.Any())
            return query.Where(x => false); // ← IQueryable vacío, sin materializar

        var predicado = PredicateBuilder.New<T>(false);

        foreach (var sucursalId in sucursalesAsignadas)
        {
            var id = sucursalId; // ← captura local, evita bug de closure
            var parametro = selectorSucursalId.Parameters[0];
            var cuerpo = Expression.Equal(selectorSucursalId.Body, Expression.Constant(id));
            var lambda = Expression.Lambda<Func<T, bool>>(cuerpo, parametro);

            predicado = predicado.Or(lambda);
        }

        return query.AsExpandable().Where(predicado);
    }
}