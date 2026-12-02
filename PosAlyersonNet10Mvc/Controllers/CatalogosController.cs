using LinqKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAlyersonNet10Mvc.Controllers;

public record ItemCatalogo(Guid Value, string Text, string? Group = null, bool Disabled = false);

[Authorize]
public class CatalogosController : BaseController
{
    private readonly IProveedoresApp _proveedoresApp;
    private readonly ICategoriasApp _categoriasApp;
    private readonly IProductosApp _productosApp;
    private readonly ISucursalesApp _sucursalesApp;
    private readonly IDescuentosApp _descuentosApp;

    public CatalogosController(IProveedoresApp proveedoresApp,
                               IProductosApp productosApp,
                               ICategoriasApp categoriasApp,
                               ISucursalesApp sucursalesApp,
                               IDescuentosApp descuentosApp)
    {
        _proveedoresApp = proveedoresApp;
        _productosApp = productosApp;
        _categoriasApp = categoriasApp;
        _sucursalesApp = sucursalesApp;
        _descuentosApp = descuentosApp;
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
    public async Task<IActionResult> GetAllSucursales()
         => CustomResponse((await _sucursalesApp.GetAllAsync())
                                                .Select(p => new ItemCatalogo(p.Id, p.Nombre)));

    [HttpGet]
    public async Task<IActionResult> GetAllProductos()
        => CustomResponse((await _productosApp.GetAllProductoSucursaleActiveAsync())
                                              .Select(p => new ItemCatalogo(p.Id, p.NombreProducto, p.NombreSucursal)));
    [HttpGet, RequierePermiso("Descuentos_crear", "Descuentos_editar")]
    public async Task<IActionResult> GetAllProductosDescuentos(string param)
    {
        var resultado = await _productosApp.BuscarAsync( new BuscarProductosFiltro (param, null, null, false), false);

        resultado.ForEach(p =>
        {
            if (p.TieneDescuento)
            {
                p.Nombre += " — 🏷️ Ya tiene descuento activo";
            }
        });

        return CustomResponse(resultado.Select(p => new ItemCatalogo(p.Id, p.Nombre, Disabled: p.TieneDescuento)));
    }

    [HttpGet, RequierePermiso("Cotizaciones_crear", "Cotizaciones_editar", "Ventas_ver")]   // Ventas_ver = quien puede abrir el POS
    public async Task<IActionResult> BuscarProductos(string? param, Guid? categoriaId, Guid? sucursalId, bool soloConStock = false)
        => CustomResponse(await _productosApp.BuscarAsync(
               new BuscarProductosFiltro(param,
                                         categoriaId,
                                         sucursalId,
                                         soloConStock), incluirCosto: false));

    [HttpGet, RequierePermiso("EntradasMercancia_crear", "EntradasMercancia_editar")]
    public async Task<IActionResult> BuscarProductosCompra(string? param, Guid? sucursalId)
        => CustomResponse(await _productosApp.BuscarAsync(
               new BuscarProductosFiltro(param,
                                         null,
                                         sucursalId,
                                         false), incluirCosto: true));

}
