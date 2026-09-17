using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface ISucursalesRepositorio
{
    Task<ValidationResult> AddAsync(Sucursales entidad);
    Task<ValidationResult> DeleteAsync(Sucursales entidad);
    Task<Sucursales?> GetByIdAsync(Guid id);
    Task<IQueryable<Sucursales>> GetQueryable(bool sinFiltro = false);
    Task<ValidationResult> InactivateAsync(Sucursales entidad);
    Task<ValidationResult> UpdateAsync(Sucursales entidad);
}
