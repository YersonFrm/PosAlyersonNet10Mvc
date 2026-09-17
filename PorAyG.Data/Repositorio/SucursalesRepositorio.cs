using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class SucursalesRepositorio : BaseRepositorio, ISucursalesRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public SucursalesRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public async Task<IQueryable<Sucursales>> GetQueryable(bool sinFiltro = false)
    {
        var query = _context.Sucursales.AsQueryable();

        if (sinFiltro)
        {
            query = query.FiltrarPorSucursalesAsignadas(_sessionServicios, null, x => x.Id);
        }

        return query;
    }

    public async Task<Sucursales?> GetByIdAsync(Guid id)
        => await _context.Sucursales.FindAsync(id);

    public async Task<ValidationResult> AddAsync(Sucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Sucursales.AnyAsync(x => x.Nombre == entidad.Nombre))
            {
                validacion.Errors.Add(new ValidationFailure("Sucursales", "La sucursal ya existe."));
            }

            // Si es principal, quitar principal de las demás
            if (entidad.EsPrincipal)
                await _context.Sucursales
                    .Where(x => x.EsPrincipal)
                    .ExecuteUpdateAsync(x =>
                        x.SetProperty(s => s.EsPrincipal, false));

            entidad.CreadoEn = DateTime.Now;
            entidad.ActualizadoEn = DateTime.Now;

            if (validacion.IsValid)
            {
                await _context.Sucursales.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Sucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var existente = await _context.Sucursales.FindAsync(entidad.Id);
            if (existente == null)
            {
                validacion.Errors.Add(new ValidationFailure("Id",
                    "Sucursal no encontrada."));
                return;
            }

            // Si es principal, quitar principal de las demás
            if (entidad.EsPrincipal && !existente.EsPrincipal)
                await _context.Sucursales
                    .Where(x => x.EsPrincipal && x.Id != entidad.Id)
                    .ExecuteUpdateAsync(x =>
                        x.SetProperty(s => s.EsPrincipal, false));


            existente.Nombre = entidad.Nombre;
            existente.RNC = entidad.RNC;
            existente.Direccion = entidad.Direccion;
            existente.Telefono = entidad.Telefono;
            existente.Email = entidad.Email;
            existente.Slogan = entidad.Slogan;
            existente.CobrarItbis = entidad.CobrarItbis;
            existente.PorcentajeItbis = entidad.PorcentajeItbis;
            existente.EsPrincipal = entidad.EsPrincipal;
            existente.Estado = entidad.Estado;
            existente.ActualizadoEn = DateTime.Now;

            if (entidad.Logo != null && entidad.Logo.Length > 0)
                existente.Logo = entidad.Logo;

            if (validacion.IsValid)
            {
                _context.Sucursales.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(Sucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.Sucursales.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Sucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Sucursales.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
