using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface IProveedoresApp
{
    Task<ValidationResult> AddAsync(ProveedoresViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<ProveedoresViewModel>> GetAllActiveAsync();
    Task<IEnumerable<ProveedoresViewModel>> GetAllAsync();
    Task<DtResult<ProveedoresQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<ProveedoresViewModel?> GetByIdAsync(Guid id);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(ProveedoresViewModel viewModel);
}
