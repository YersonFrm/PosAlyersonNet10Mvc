using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class ClienteRepositorio : BaseRepositorio, IClienteRepositorio
{
    private readonly ApplicationDbContext _context;

    public ClienteRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IQueryable<Clientes>> GetQueryable()
        => _context.Clientes.AsQueryable();

    public async Task<Clientes?> GetByIdAsync(Guid id)
        => await _context.Clientes.FindAsync(id);

    public async Task<ValidationResult> AddAsync(Clientes entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Clientes.AnyAsync(x => x.RncCedula == entidad.RncCedula))
            {
                validacion.Errors.Add(new ValidationFailure("Clientes", "El cliente ya existe."));
            }

            if (validacion.IsValid)
            {
                await _context.Clientes.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Clientes entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Clientes.AnyAsync(x => x.RncCedula == entidad.RncCedula && x.Id != entidad.Id))
            {
                validacion.Errors.Add(new ValidationFailure("Clientes", "El cliente ya existe."));
            }

            if (validacion.IsValid)
            {
                _context.Clientes.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(Clientes entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.Clientes.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Clientes entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Clientes.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
