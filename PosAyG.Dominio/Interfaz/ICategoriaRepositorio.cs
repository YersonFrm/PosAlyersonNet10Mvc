using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface ICategoriaRepositorio
{
    Task<ValidationResult> AddAsync(Categorias entidad);
    Task<ValidationResult> DeleteAsync(Categorias entidad);
    Task<Categorias?> GetByIdAsync(Guid id);
    Task<IQueryable<Categorias>> GetQueryable();
    Task<ValidationResult> InactivateAsync(Categorias entidad);
    Task<ValidationResult> UpdateAsync(Categorias entidad);
}
