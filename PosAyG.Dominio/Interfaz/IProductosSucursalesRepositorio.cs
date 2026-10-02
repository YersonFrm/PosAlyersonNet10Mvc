using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Dominio.Interfaz;

public interface IProductosSucursalesRepositorio
{
    Task<ValidationResult<Guid>> AddAsync(Productos entidad);
    Task<ValidationResult> DeleteAsync(ProductoSucursales entidad);
    Task<ProductoSucursales?> GetByIdAsync(Guid id);
    IQueryable<ProductoSucursales> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(ProductoSucursales entidad);
    Task<ValidationResult> UpdateAsync(Productos entidad);
}
