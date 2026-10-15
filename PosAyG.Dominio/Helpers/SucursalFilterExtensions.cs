using LinqKit;
using Microsoft.EntityFrameworkCore;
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
        // Sin el permiso: solo la activa. sucursalIdOpt se ignora (el filtro del DataTable ni se muestra).
        if (!session.PuedeGestionarSucursales)
            return query.Where(Igual(selectorSucursalId, session.ObtenerSucursalId()));

        var asignadas = session.ObtenerSucursalesDisponibles();

        // Con filtro puntual: solo si está entre las asignadas
        var alcance = sucursalIdOpt.HasValue && sucursalIdOpt != Guid.Empty
            ? asignadas.Where(id => id == sucursalIdOpt.Value).ToList()
            : asignadas;

        if (alcance.Count == 0) return query.Where(x => false);

        var predicado = PredicateBuilder.New<T>(false);
        foreach (var id in alcance)
            predicado = predicado.Or(Igual(selectorSucursalId, id));

        // IgnoreQueryFilters: si no, el filtro global lo dejaría otra vez en la activa
        return query.IgnoreQueryFilters().AsExpandable().Where(predicado);
    }

    private static Expression<Func<T, bool>> Igual<T>(Expression<Func<T, Guid>> selector, Guid id)
        => Expression.Lambda<Func<T, bool>>(
               Expression.Equal(selector.Body, Expression.Constant(id)),
               selector.Parameters[0]);
}