using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas.Cotizaciones;

namespace PosAyG.Aplicacion.Interfaz;

public interface ICotizacionesApp
{
    Task<ValidationResult> AddAsync(CotizacionesViewModel viewModel);
    Task<ValidationResult> CambioEstadoAsync(Guid Id, string nuevoEstado);
    Task<ValidationResult<Guid>> ConvertirAVentaByCotizacionIdAsync(Guid Id);
    Task<IEnumerable<CotizacionesViewModel>> GetAllAceptadaBySucursalIdAsync(Guid sucursalId);
    Task<IEnumerable<CotizacionesViewModel>> GetAllAsync();
    Task<DtResult<CotizacionesQuerys>> GetAllQueryAsync(DtParameters dtParameters, Guid? sucursalId = null);
    Task<CotizacionesViewModel?> GetByIdAsync(Guid Id);
    Task<ValidationResult> UpdateAsync(CotizacionesViewModel viewModel);
}
