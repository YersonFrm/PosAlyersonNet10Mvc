using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Interfaz;

public interface ISucursalesApp
{
    Task<ValidationResult> AddAsync(SucursalesViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<SucursalesViewModel>> GetAllAsync(bool sinFiltro = false);
    Task<DtResult<SucursalesQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<SucursalesViewModel?> GetByIdAsync(Guid? id = null);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(SucursalesViewModel viewModel);
}
