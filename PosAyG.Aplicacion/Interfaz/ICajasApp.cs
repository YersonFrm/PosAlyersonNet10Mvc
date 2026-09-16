using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Entidades;
using PosAyG.Share.Ventas;

namespace PosAyG.Aplicacion.Interfaz;

public interface ICajasApp
{
    Task<ValidationResult> AddAsync(CajasViewModel viewModel);
    Task<IEnumerable<CajasViewModel>> GetAllAsync();
    Task<DtResult<CajasViewModel>> GetAllQueryAsync(DtParameters dtParameters);
    Task<CajasViewModel?> GetByIdAsync(Guid id);
    Task<IEnumerable<CajasAbiertasViewModel>> GetCajasAbiertasAsync(Guid? sucursalId = null);
    Task<IEnumerable<CortesCajas>> GetCortesCajasByCajaIdAsync(Guid cajaId);
    Task<CajasViewModel?> GetPorUsuarioIdAsync(Guid usuarioId);
    Task<ValidationResult> UpdateAsync(CajasViewModel viewModel);
}
