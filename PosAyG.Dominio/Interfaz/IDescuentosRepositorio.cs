using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IDescuentosRepositorio
{
    Task<ValidationResult> AddAMasivosync(List<Descuentos> entidades);
    Task<ValidationResult> AddAsync(Descuentos entidad);
    Task<ValidationResult> DeleteAsync(Descuentos entidad);
    Task<Descuentos?> GetByIdAsync(Guid id);
    IQueryable<Descuentos> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Descuentos entidad);
    Task<ValidationResult> UpdateAsync(Descuentos entidad);
}
