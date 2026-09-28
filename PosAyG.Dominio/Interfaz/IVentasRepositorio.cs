using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Request.Ventas;
using System.Linq.Expressions;

namespace PosAyG.Dominio.Interfaz;

public interface IVentasRepositorio
{
    Task<ValidationResult<ProcesarVentaResponse>> AddAsync(ProcesarVentaRequest request, Cotizaciones? cotizaciones = null);
    Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request);
    Task<Venta?> GetByIdAsync(Guid id);
    IQueryable<Venta> GetByIdFunc(Expression<Func<Venta, bool>> predicate);
    IQueryable<Venta> GetQueryable(Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Venta entidad, string motivo);
    Task<ValidationResult> OpenAsync(Caja caja);
}
