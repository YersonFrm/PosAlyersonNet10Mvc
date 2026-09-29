using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Dominio.Request.Ventas;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Ventas.Ventas;

namespace PosAyG.Aplicacion.Interfaz;

public interface IVentasApp
{
    Task<ValidationResult<ProcesarVentaResponse>> AddAsync(ProcesarVentaRequest request);
    Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request);
    Task<IEnumerable<VentasQuerys>> GetAllAsync(Guid? sucursalId = null);
    Task<IEnumerable<VentasViewModel>> GetAllAsync(string? fechaDesde = null, string? fechaHasta = null, string? estado = null, string? metodoPago = null, Guid? sucursalId = null, Guid? cajaId = null);
    Task<DtResult<VentasQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null, string? fechaDesde = null, string? fechaHasta = null, string? estado = null, string? metodoPago = null, Guid? sucursalId = null, Guid? cajaId = null);
    Task<VentasViewModel> GetById(Guid Id);
    Task<VentasQuerys> GetByIdAsync(Guid Id);
    Task<ResumenVentasViewModel> GetResumenAsync(string? fechaDesde = null, string? fechaHasta = null, string? estado = null, string? metodoPago = null, Guid? sucursalId = null, Guid? cajaId = null);
    Task<IEnumerable<VentasViewModel>> GetVentasByCajaId(Guid Id);
    Task<IEnumerable<VentasQuerys>> GetVentasByClienteId(Guid Id);
    Task<ValidationResult> InactivateAsync(Guid id, string motivo);
    Task<ValidationResult> OpenAsync(Guid cajaId, decimal fondoApertura);
}
