using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface IEntradaMercanciasApp
{
    Task<ValidationResult> AddAsync(EntradaMercanciaViewModel viewModel);
    Task<ValidationResult> ConfirmarAsync(Guid id);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<EntradaMercanciaViewModel>> GetAllAsync();
    Task<IEnumerable<EntradaMercanciaViewModel>> GetAllByProveedorId(Guid proveedorId);
    Task<DtResult<EntradaMercanciaQuerys>> GetAllQueryAsync(DtParameters dtParameters,
                                                    Guid? sucursalId = null,
                                                    string? fechaDesde = null,
                                                    string? fechaHasta = null);
    Task<EntradaMercanciaViewModel?> GetByIdAsync(Guid id);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> ReabrirAsync(Guid id);
    Task<ValidationResult> UpdateAsync(EntradaMercanciaViewModel viewModel);
}
