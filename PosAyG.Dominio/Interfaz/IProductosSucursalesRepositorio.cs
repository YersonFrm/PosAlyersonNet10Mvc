using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IProductosSucursalesRepositorio
{
    Task<ValidationResult> AddAsync(Productos entidad);
    Task<ValidationResult> DeleteAsync(ProductoSucursales entidad);
    Task<ProductoSucursales?> GetByIdAsync(Guid id);
    IQueryable<ProductoSucursales> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(ProductoSucursales entidad);
    Task<ValidationResult> UpdateAsync(Productos entidad);
}
