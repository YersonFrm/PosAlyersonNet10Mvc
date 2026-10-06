using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface ICajasRepositorio
{
    Task<ValidationResult> AddAsync(Caja entidad);
    Task<ValidationResult> AddAsync(List<Caja> entidad);
    Task<ValidationResult> DeleteAsync(Caja entidad);
    Task<Caja?> GetByIdAsync(Guid id);
    Task<Caja?> GetByUsuarioIdAsync(Guid id);
    IQueryable<Caja> GetQueryable(Guid? sucursalId = null);
    IQueryable<Caja> GetQueryableIgnoreFilter(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Caja entidad);
    Task<ValidationResult> UpdateAsync(Caja entidad);
}
