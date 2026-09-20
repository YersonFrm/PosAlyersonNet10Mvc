using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface ICategoriasApp
{
    Task<ValidationResult> AddAsync(CategoriasViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<CategoriasViewModel>> GetAllActivoAsync();
    Task<IEnumerable<CategoriasViewModel>> GetAllAsync();
    Task<DtResult<CategoriasQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<CategoriasViewModel?> GetByIdAsync(Guid id);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(CategoriasViewModel viewModel);
}
