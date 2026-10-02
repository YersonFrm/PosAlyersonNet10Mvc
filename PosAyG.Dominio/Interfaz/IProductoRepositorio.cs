using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Dominio.Interfaz;

public interface IProductosRepositorio
{
    Task<ValidationResult<string>> AddAsync(Productos entidad);
    Task<ValidationResult> DeleteAsync(Productos entidad);
    Task<Productos?> GetByIdAsync(Guid id);
    IQueryable<Productos> GetQueryable();
    Task<ValidationResult> InactivateAsync(Productos entidad);
    Task<ValidationResult> UpdateAsync(Productos entidad);
}
