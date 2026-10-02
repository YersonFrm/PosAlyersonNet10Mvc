using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class CategoriaRepositorio : BaseValidationRepositorio, ICategoriaRepositorio
{
    private readonly ApplicationDbContext _context;

    public CategoriaRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<Categorias> GetQueryable() => 
        _context.Categorias.AsQueryable();

    public async Task<Categorias?> GetByIdAsync(Guid id) => 
        await _context.Categorias.FindAsync(id);

    public async Task<ValidationResult> AddAsync(Categorias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Categorias.AnyAsync(x => x.Nombre == entidad.Nombre))
            {
                validacion.Errors.Add(new ValidationFailure("Categorias", "La categoría ya existe."));
            }

            if (validacion.IsValid)
            {
                await _context.Categorias.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Categorias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Categorias.AnyAsync(x => x.Nombre == entidad.Nombre && x.Id != entidad.Id))
            {
                validacion.Errors.Add(new ValidationFailure("Categorias", "La categoría ya existe."));
            }

            if (validacion.IsValid)
            {
                _context.Categorias.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(Categorias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.Categorias.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Categorias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Categorias.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
