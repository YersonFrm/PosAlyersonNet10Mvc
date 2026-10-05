using FluentValidation.Results;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using Microsoft.EntityFrameworkCore;

namespace PorAyG.Data.Repositorio;

public class ProveedorRepositorio : BaseValidationRepositorio, IProveedorRepositorio
{
    private readonly ApplicationDbContext _context;

    public ProveedorRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Proveedores> GetQueryable()
        => _context.Proveedores.AsQueryable();


    public async Task<Proveedores?> GetByIdAsync(Guid id)
        => await _context.Proveedores.FindAsync(id);


    public async Task<ValidationResult> AddAsync(Proveedores entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Proveedores.AnyAsync(x => x.Rnc == entidad.Rnc || x.RazonSocial == entidad.RazonSocial))
            {
                validacion.Errors.Add(new ValidationFailure("Proveedores", "El registro ya existe."));
            }

            if (validacion.IsValid)
            {
                await _context.Proveedores.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }


    public async Task<ValidationResult> UpdateAsync(Proveedores entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Proveedores.AnyAsync(x => x.Rnc == entidad.Rnc && x.Id != entidad.Id))
            {
                validacion.Errors.Add(new ValidationFailure("Proveedores", "El registro ya existe."));
            }

            if (validacion.IsValid)
            {
                _context.Proveedores.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }


    public async Task<ValidationResult> InactivateAsync(Proveedores entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.Proveedores.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }


    public async Task<ValidationResult> DeleteAsync(Proveedores entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Proveedores.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
