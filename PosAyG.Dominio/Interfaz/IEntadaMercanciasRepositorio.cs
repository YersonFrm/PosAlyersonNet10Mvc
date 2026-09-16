using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IEntadaMercanciasRepositorio
{
    Task<ValidationResult> AddAsync(EntradasMercancias entidad);
    Task<ValidationResult> ConfirmarAsync(EntradasMercancias entidad);
    Task<ValidationResult> DeleteAsync(EntradasMercancias entidad);
    Task<EntradasMercancias?> GetByIdAsync(Guid id);
    Task<IQueryable<EntradasMercancias>> GetQueryable();
    Task<ValidationResult> InactivateAsync(EntradasMercancias entidad);
    Task<ValidationResult> ReabrirAsync(EntradasMercancias entidad);
    Task<ValidationResult> UpdateAsync(EntradasMercancias entidad);
}
