using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;


namespace PorAyG.Data.Repositorio;

public class DescuentosRepositorio : BaseValidationRepositorio, IDescuentosRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public DescuentosRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public IQueryable<Descuentos> GetQueryable(Guid? sucursalId = null)
        => _context.Descuentos
            .Include(x => x.ProductoSucursal)
            .Include(x => x.ProductoSucursal.Producto)
            .Include(x => x.ProductoSucursal.Sucursal)
            .Where(x => x.ProductoSucursal != null)
            .AsSplitQuery()
            .FiltrarPorSucursalesAsignadas(_sessionServicios,
                                           sucursalId,
                                           x => x.ProductoSucursal!.SucursalId);

    public async Task<Descuentos?> GetByIdAsync(Guid id) =>
        await _context.Descuentos
              .Include(x => x.ProductoSucursal)
              .Include(x => x.ProductoSucursal.Producto)
              .Include(x => x.ProductoSucursal.Sucursal)
              .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ValidationResult> AddAsync(Descuentos entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Descuentos.AnyAsync(x =>
                x.ProductoSucursalId == entidad.ProductoSucursalId && x.Estado))
            {
                validacion.Errors.Add(new ValidationFailure("Descuento",
                "Este producto ya tiene un descuento activo en esta sucursal."));
            }

            if (validacion.IsValid)
            {
                await _context.Descuentos.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> AddAMasivosync(List<Descuentos> entidades)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (validacion.IsValid)
            {
                await _context.Descuentos.AddRangeAsync(entidades);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Descuentos entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {     
            // Verificar que no exista otro descuento activo para ese producto
            if (entidad.Estado && await _context.Descuentos.AnyAsync(x =>
                x.ProductoSucursalId == entidad.ProductoSucursalId &&
                x.Estado &&
                x.Id != entidad.Id))
            {
                validacion.Errors.Add(new ValidationFailure("Descuento",
                    "Este producto ya tiene un descuento activo."));
            }

            if (validacion.IsValid)
            {
                _context.Descuentos.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(Descuentos entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.Descuentos.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Descuentos entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Descuentos.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
