using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IProductoImagenesRepositorio
{
    Task<ValidationResult> AddAsync(ProductoImagenes entidad);
    Task<ValidationResult> DeleteAsync(ProductoImagenes entidad);
    IQueryable<ProductoImagenes> GetAllAsync();
    Task<ProductoImagenes?> GetByIdAsync(Guid Id);
    Task<ValidationResult> UpdateAsync(ProductoImagenes entidad);
    Task<ValidationResult> UpdateAsync(List<ProductoImagenes> entidad);
}
