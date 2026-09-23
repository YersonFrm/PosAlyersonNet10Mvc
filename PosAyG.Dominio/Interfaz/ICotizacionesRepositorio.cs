using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Dominio.Interfaz;

public interface ICotizacionesRepositorio
{
    Task<ValidationResult> AddAsync(Cotizaciones entidad);
    Task<ValidationResult<Guid>> ConvertirATransaccionAsync(Cotizaciones cotizacion, Guid usuarioId, Guid cajaId);
    Task<ValidationResult> DeleteAsync(Cotizaciones entidad);
    Task<Cotizaciones?> GetByIdAsync(Guid id);
    IQueryable<Cotizaciones> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Cotizaciones entidad);
    Task<ValidationResult> UpdateAsync(Cotizaciones entidad);
}
