using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IProveedorRepositorio
{
    Task<ValidationResult> AddAsync(Proveedores entidad);
    Task<ValidationResult> DeleteAsync(Proveedores entidad);
    Task<Proveedores?> GetByIdAsync(Guid id);
    Task<IQueryable<Proveedores>> GetQueryable();
    Task<ValidationResult> InactivateAsync(Proveedores entidad);
    Task<ValidationResult> UpdateAsync(Proveedores entidad);
}
