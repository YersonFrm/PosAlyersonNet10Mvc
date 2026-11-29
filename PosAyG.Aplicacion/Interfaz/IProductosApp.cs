using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Interfaz;

public interface IProductosApp
{
    Task<ValidationResult> AddAsync(ProductosViewModel viewModel, List<IFormFile>? imagenesNuevas);
    Task<IEnumerable<ProductosVentasViewModel>> BuscarProductosVentasAsync(string param, Guid? categoriaId = null);
    Task<ValidationResult> DeleteProductoAsync(Guid id);
    Task<IEnumerable<ProductoSucursalesViewModel>> GetAllProductoSucursaleActiveAsync();
    Task<IEnumerable<ProductosViewModel>> GetAllProductoAsync();
    Task<DtResult<ProductoSucursalesQuerys>> GetAllQueryProductoSucursaleAsync(DtParameters dtParameters, Guid? sucursalId);
    Task<ProductosViewModel?> GetProductoByIdAsync(Guid id);
    Task<ValidationResult> InactivateProductoAsync(Guid id);
    Task<ProductoSucursalesViewModel?> GetByCodigoBarra(string param);
    Task<IEnumerable<ProductoSucursalesViewModel>> GetProductosBajosStock(Guid? sucursalId = null);
    Task<ValidationResult> UpdateAsync(ProductosViewModel viewModel, List<IFormFile>? imagenesNuevas);
    Task<List<ProductoSucursalesViewModel>> GetListProductoSucursaleByProductoId(Guid Id);
    Task<ProductoSucursalesViewModel?> GetProductoSucursaleByProductoSucursalId(Guid Id);
    Task<ProductoSucursalesViewModel?> GetProductoSucursaleById(Guid Id);
    Task<IEnumerable<ProductoSucursalesViewModel>> GetProductosSucursaleBySucursalId(Guid? Id = null);
    Task<ValidationResult> DeleteProductoImagenesAsync(Guid id);
    Task<IEnumerable<ProductoBuscadoViewModel>> BuscarAsync(BuscarProductosFiltro f, bool incluirCosto);
}
