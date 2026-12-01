using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Ventas.Ventas;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Descuentos", "Ventas")]
public class DescuentosController : BaseController
{
    private readonly IDescuentosApp _descuentosServicio;
    private readonly IProductosApp _productosServicio;
    private readonly ISessionServicios _sessionServicio;
    private readonly ISucursalesApp _sucursalesServicio;
    public DescuentosController(
        IDescuentosApp descuentos,
        IProductosApp productos,

        ISessionServicios session,
        ISucursalesApp sucursales)
    {
        _descuentosServicio = descuentos;
        _productosServicio = productos;
        _sessionServicio = session;
        _sucursalesServicio = sucursales;
    }

    [HttpGet]
    public IActionResult Index() => View();


    [HttpGet]
    public async Task<IActionResult> Masivo() => View();


    [HttpGet]
    public async Task<IActionResult> ProductosParaMasivo()
    {
        var productos = await _productosServicio.GetAllProductoSucursaleActiveAsync();

        var descuentosActivos = await _descuentosServicio.GetDescuentosActivos();

        var resultado = productos.Select(x => new
        {
            Id = x.Id, // ← ProductoSucursalId
            Nombre = x.NombreProducto,
            PrecioVenta = x.PrecioVenta,
            Categoria = x.NombreCategoria,
            NombreSucursal = x.NombreSucursal,
            TieneDescuento = descuentosActivos.Any(d => d.ProductoSucursalId == x.Id)
        });

        return Json(resultado);
    }




    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters,
                                           string? fechaDesde = null,
                                           string? fechaHasta = null,
                                           Guid? sucursalId = null)
        => Json(await _descuentosServicio.GetAllQueryAsync(dtParameters, fechaDesde, fechaHasta, sucursalId));


    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        var esSuperAdmin = _sessionServicio.IsSuperAdmin;

        var viewmodel = new DescuentosViewModel
        {
            Estado = true,
            FechaExpiracion = DateTime.Now.AddDays(7),
            ListaSucursales = Enumerable.Empty<PosAyG.Share.Helpers.SelectListItem>(),
            CreadoEn = DateTime.Today
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _descuentosServicio.GetByIdAsync(Id);
            if (viewmodel is null) return NotFound();
        }

        if (_sessionServicio.IsSuperAdmin ||  _sessionServicio.PuedeGestionarSucursales)
        {
            var sucursales = await _sucursalesServicio.GetAllAsync();
            viewmodel.ListaSucursales = sucursales.ToSelectList(
                text: s => s.Nombre,
                value: s => s.Id.ToString(),
                conIndice: true);

            if (viewmodel.Id != Guid.Empty)
            {
                var sucursalProducto = await _productosServicio.GetProductoSucursaleById(viewmodel.ProductoSucursalId);
                viewmodel.SucursalesSeleccionadas.Add(sucursalProducto!.SucursalId);
            }
        }
        else
        {
            var productosdb = await _productosServicio.GetAllProductoSucursaleActiveAsync();
            var listaProductos = productosdb.ToSelectList(
                text: c => $"{c.NombreProducto} - {c.PrecioVenta:C}",
                value: c => c.Id.ToString(),
                conIndice: true)
                .ToList();

            var descuentosActivos = await _descuentosServicio.GetDescuentosActivos();

            foreach (var item in listaProductos)
            {
                if (descuentosActivos.Any(x => x.ProductoSucursalId == Guid.Parse(item.Value)))
                {
                    item.Text += " — 🏷️ Ya tiene descuento activo";
                    item.Disabled = true;
                }
            }

            viewmodel.ListaProductos = listaProductos;
        }

        return View(viewmodel);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(DescuentosViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _descuentosServicio.AddAsync(viewmodel)
            : await _descuentosServicio.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarMasivo([FromBody] DescuentoMasivoViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);
        var resultado = await _descuentosServicio.AddMasivosAsync(viewmodel);
        return CustomResponse(resultado);
    }


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(Guid Id)
        => CustomResponse(await _descuentosServicio.DeleteAsync(Id));


    [HttpGet]
    public async Task<IActionResult> BuscarProducto(string param)
    {
        if (string.IsNullOrWhiteSpace(param)) return Json(new List<object>());

        var productos = await _productosServicio.GetAllProductoSucursaleActiveAsync();
        var descuentos = await _descuentosServicio.GetDescuentosActivos();

        var resultado = productos
            .Where(x => x.NombreProducto.Contains(param, StringComparison.OrdinalIgnoreCase) ||
                        x.CodigoBarras.Contains(param, StringComparison.OrdinalIgnoreCase))
            .Select(x =>
            {
                var descuento = descuentos.FirstOrDefault(d => d.ProductoSucursalId == x.Id);
                return new
                {
                    x.Id,
                    Nombre = x.NombreProducto,
                    x.CodigoBarras,
                    //x.StockActual,
                    PrecioVenta = descuento != null ? descuento.PrecioConDescuento : x.PrecioVenta,
                    PrecioOriginal = x.PrecioVenta,
                    TieneDescuento = descuento != null,
                    PorcentajeDescuento = descuento?.Tipo == "Porcentaje" ? descuento.Valor : (decimal?)null
                };
            });

        return Json(resultado);
    }


    [HttpGet]
    public async Task<IActionResult> ObtenerPrecioProducto(Guid id)
    {
        var producto = await _productosServicio.GetProductoSucursaleByProductoSucursalId(id);
        if (producto == null) return NotFound();
        return Json(new { precioVenta = producto.PrecioVenta });
    }


    [HttpGet]
    public async Task<IActionResult> ProductosPorSucursales([FromQuery] List<Guid> sucursalIds)
    {
        if (!sucursalIds.Any()) return Json(new List<object>());

        var productos = await _productosServicio.GetAllProductoSucursaleActiveAsync();
        var conDescuento = (await _descuentosServicio.GetDescuentosActivos())
                               .Select(d => d.ProductoSucursalId)
                               .ToHashSet();

        var resultado = productos
            .Where(x => sucursalIds.Contains(x.SucursalId) && x.Estado && !conDescuento.Contains(x.Id))
            .Select(x => new
            {
                value = x.Id.ToString(),
                text = x.NombreProducto + $" — {x.PrecioVenta:C}",
                sucursalId = x.SucursalId.ToString(),
                sucursal = x.NombreSucursal
            })
            .OrderBy(x => x.sucursal)
            .ThenBy(x => x.text);

        return Json(resultado);
    }

}
