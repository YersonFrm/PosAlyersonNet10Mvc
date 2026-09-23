using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Entidades;
using PosAyG.Share.Ventas;

namespace PosAyG.Aplicacion.Interfaz;

public interface ICajasApp
{
    Task<ValidationResult> AddAsync(CajasViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<CajasViewModel>> GetAllAsync();
    Task<DtResult<CajasViewModel>> GetAllQueryAsync(DtParameters dtParameters, Guid? sucursalId = null);
    Task<CajasViewModel?> GetByIdAsync(Guid id);
    Task<IEnumerable<CajasAbiertasViewModel>> GetCajasAbiertasAsync(Guid? sucursalId = null);
    Task<IEnumerable<CortesCajas>> GetCortesCajasByCajaIdAsync(Guid cajaId);
    Task<CajasViewModel?> GetPorUsuarioIdAsync(Guid usuarioId);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(CajasViewModel viewModel);
}
