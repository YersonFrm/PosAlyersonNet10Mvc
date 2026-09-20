using FluentValidation.Results;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface IProductoSucursalesApp
{
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<ProductoSucursalesViewModel>> GetBySucursalId(Guid Id);
    Task<List<ProductoSucursalesViewModel>> GetListByProductoId(Guid Id);
    Task<ValidationResult> InactivateAsync(Guid id);
}
