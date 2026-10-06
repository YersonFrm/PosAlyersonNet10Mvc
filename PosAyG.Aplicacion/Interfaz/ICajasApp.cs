using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.ViewsModels.Ventas.Ventas;

namespace PosAyG.Aplicacion.Interfaz;

public interface ICajasApp
{
    Task<ValidationResult> AddAsync(CajasViewModel viewModel);
    Task<ValidationResult<RegistrarMovimientoResponse>> AddAsync(RegistrarMovimientoRequest request);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<CajasViewModel>> GetAllAsync();
    Task<IEnumerable<MovimientosCajaViewModel>> GetAllMovimientosAsync(string? fechaDesde = null, string? fechaHasta = null, Guid? cajaId = null, string? tipo = null, Guid? sucursalId = null);
    Task<DtResult<CajasQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null, Guid? sucursalId = null);
    Task<DtResult<MovimientosCajaQuerys>> GetAllQueryMovimientosAsync(DtParameters? dtParameters = null, string? fechaDesde = null, string? fechaHasta = null, Guid? cajaId = null, string? tipo = null, Guid? sucursalId = null);
    Task<CajasViewModel?> GetByIdAsync(Guid id);
    Task<CajasViewModel?> GetByIdAsyncWithOutFilter(Guid id);
    Task<IEnumerable<CajasAbiertasViewModel>> GetCajasAbiertasAsync(Guid? sucursalId = null);
    Task<IEnumerable<CajasCortesViewModel>> GetCortesCajasByCajaIdAsync(Guid cajaId);
    Task<CajasViewModel?> GetPorUsuarioIdAsync(Guid usuarioId);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(CajasViewModel viewModel);
}
