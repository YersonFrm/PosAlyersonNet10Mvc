using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IProductoRepositorio
{
    Task<ValidationResult> AddAsync(Productos entidad);
    Task<ValidationResult> DeleteAsync(Productos entidad);
    Task<Productos?> GetByIdAsync(Guid id);
    IQueryable<ProductoSucursales> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Productos entidad);
    Task<ValidationResult> UpdateAsync(Productos entidad);
}
