using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Share.ViewsModels;

namespace PosAlyersonNet10Mvc.Controllers;

public record ItemCatalogo(Guid Value, string Text, string? Group = null);

public class CatalogosController : BaseController
{
    private readonly IProveedoresApp _proveedoresApp;
    private readonly ICategoriasApp _categoriasApp;
    private readonly IProductosApp _productosApp;

    public CatalogosController(IProveedoresApp proveedoresApp,
                               IProductosApp productosApp,
                               ICategoriasApp categoriasApp)
    {
        _proveedoresApp = proveedoresApp;
        _productosApp = productosApp;
        _categoriasApp = categoriasApp;
    }

    [HttpGet, RequierePermiso("proveedores_ver")]
    public async Task<IActionResult> GetAllProveedores()
        => CustomResponse((await _proveedoresApp.GetAllAsync())
                                                .Select(p => new ItemCatalogo(p.Id, p.RazonSocial)));


    [HttpGet, RequierePermiso("categorias_ver")]
    public async Task<IActionResult> GetAllCategorias()
            => CustomResponse((await _categoriasApp.GetAllAsync())
                                                .Select(p => new ItemCatalogo(p.Id, p.Nombre, p.NombrePadre)));




    [HttpGet]
    public async Task<IActionResult> BuscarProductos(string? param, Guid? categoriaId, Guid? sucursalId, bool soloConStock = false)
        => CustomResponse(await _productosApp.BuscarAsync(
               new BuscarProductosFiltro(param,
                                         categoriaId,
                                         sucursalId,
                                         soloConStock), incluirCosto: false));

    [HttpGet]
    public async Task<IActionResult> BuscarProductosCompra(string? param, Guid? sucursalId)
        => CustomResponse(await _productosApp.BuscarAsync(
               new BuscarProductosFiltro(param,
                                         null,
                                         sucursalId,
                                         false), incluirCosto: true));

}
