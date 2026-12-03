using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Dominio.Interfaz;

public interface IProductosSucursalesRepositorio
{
    Task<ValidationResult<Guid>> AddAsync(Productos entidad);
    Task<ValidationResult> DeleteAsync(ProductoSucursales entidad);
    Task<ProductoSucursales?> GetByIdAsync(Guid id);
    /// <summary>Solo lectura (sin seguimiento): producto de la sucursal, para calcular una venta.</summary>
    Task<ProductoSucursales?> GetParaVentaAsync(Guid id);
    /// <summary>Precio con descuento vigente (el más bajo si hubiera varios activos) o null si no tiene.</summary>
    Task<decimal?> GetPrecioDescuentoVigenteAsync(Guid productoSucursalId);
    IQueryable<ProductoSucursales> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(ProductoSucursales entidad);
    Task<ValidationResult> UpdateAsync(Productos entidad);
}
