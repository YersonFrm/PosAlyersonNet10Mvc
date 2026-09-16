using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface IDescuentosApp
{
    Task<ValidationResult> AddAsync(DescuentosViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<ProductosViewModel>> GetAllAsync();
    Task<DtResult<DescuentosQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null, string? fechaDesde = null, string? fechaHasta = null, Guid? sucursalId = null);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<IEnumerable<DescuentosViewModel>> ObtenerDescuentosActivos();
    Task<ValidationResult> UpdateAsync(DescuentosViewModel viewModel);
}
