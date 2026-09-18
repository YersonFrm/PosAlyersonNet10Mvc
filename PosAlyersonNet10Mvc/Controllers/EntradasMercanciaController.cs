using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Entradas", "Inventario", 3)]
public class EntradasMercanciaController : BaseController
{
    private readonly IEntradaMercanciaServicios _entradasServicio;
    private readonly ISucursalesServicios _sucursalesServicio;
    private readonly IProveedoresServicios _proveedoresServicio;
    private readonly IProductosServicios _productosServicio;
    private readonly IProductoSucursalesServicios _productosServicioSucursal;
    private readonly ISessionServicios _session;

    public EntradasMercanciaController(
        IEntradaMercanciaServicios entradas,
        IProveedoresServicios proveedores,
        IProductosServicios productos,
        ISucursalesServicios sucursales,
        ISessionServicios session,
        IProductoSucursalesServicios productosSucursal)
    {
        _entradasServicio = entradas;
        _proveedoresServicio = proveedores;
        _productosServicio = productos;
        _session = session;
        _sucursalesServicio = sucursales;
        _productosServicioSucursal = productosSucursal;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters,
                                           Guid? sucursalId = null,
                                           string? fechaDesde = null,
                                           string? fechaHasta = null)
        => Json(await _entradasServicio.Query(dtParameters, sucursalId, fechaDesde, fechaHasta));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        EntradaMercanciaViewModel viewmodel = new()
        {
            Fecha = DateTime.Now,
            Estado = EntradaMercanciaEstadoEnum.Borrador.ToString(),
            SucursalId = Guid.Empty,
            UsuarioId = _session.ObtenerUserId()
        };

        var proveedores = await _proveedoresServicio.Todos();
        var productos = await _productosServicio.Todos();

        if (Id != Guid.Empty)
        {
            var entrada = await _entradasServicio.PorId(Id);
            if (entrada is null) return NotFound();
            viewmodel = entrada;
        }


        //SI TIENE LOS PERMISOS PUEDE ELEGIR ENTRE SUCURSALES
        var sucursales = await _sucursalesServicio.Todos();
        if (sucursales.Count() > 1)
        {
            viewmodel.MostrarSucursales = true;
            viewmodel.ListaSucursales = sucursales.ToSelectList(
                text: c => c.Nombre,
                value: c => c.Id.ToString(),
                conIndice: true);
        }


        viewmodel.ListaProveedores = proveedores.ToSelectList(
            text: c => $"{c.RazonSocial}",
            value: c => c.Id.ToString(),
            conIndice: true);

        viewmodel.ListaProductos = productos.ToSelectList(
            text: c => $"{c.NombreProducto}",
            value: c => c.Id.ToString(),
            conIndice: true);

        return View(viewmodel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(EntradaMercanciaViewModel viewmodel)
    {
        var detallesJson = Request.Form["detallesJson"].ToString();
        if (!string.IsNullOrEmpty(detallesJson))
            viewmodel.Detalles = System.Text.Json.JsonSerializer
                .Deserialize<List<DetalleEntradaMercanciaViewModel>>(detallesJson, new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                })
                ?? new();

        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _entradasServicio.Crear(viewmodel)
            : await _entradasServicio.Editar(viewmodel);

        return CustomResponse(resultado);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(Guid id)
    {
        var resultado = await _entradasServicio.Confirmar(id);
        return CustomResponse(resultado);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reabrir(Guid id)
    {
        return CustomResponse(await _entradasServicio.Reabrir(id));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(Guid id)
    {
        var resultado = await _entradasServicio.Anular(id);
        return CustomResponse(resultado);
    }

    [HttpGet]
    public async Task<IActionResult> BuscarProducto(string param, Guid sucuralId)
    {
        if (string.IsNullOrWhiteSpace(param)) return Json(new List<object>());

        //var productos = await _productosServicio.Todos();
        var productosSucursal = await _productosServicioSucursal.ObtenerPorSucursales(new() { sucuralId });

        var resultado = productosSucursal
            .Where(x => x.NombreProducto.Contains(param, StringComparison.OrdinalIgnoreCase) ||
                        x.CodigoBarras.Contains(param, StringComparison.OrdinalIgnoreCase))
            .Select(x => new
            {
                Id = x.ProductoId,
                x.NombreProducto,
                x.CodigoBarras,
                x.PrecioCompra,
                x.StockActual
            });

        return Json(resultado);
    }

    //[HttpGet]
    //public async Task<IActionResult> ImprimirFactura(Guid id)
    //{
    //    var entrada = await _entradasServicio.PorId(id);
    //    if (entrada == null) return NotFound();

    //    var empresa = await _empresa.Query();
    //    if (empresa == null) return BadRequest("No hay configuración de empresa.");

    //    QuestPDF.Settings.License = LicenseType.Community;

    //    var documento = new EntradaMercanciaDocumento(entrada, empresa);
    //    var pdf = documento.GeneratePdf();

    //    return File(pdf, "application/pdf", $"Entrada-{entrada.NumeroFactura}.pdf");
    //}

    [HttpGet]
    public async Task<IActionResult> VerFactura(Guid id)
    {
        var entrada = await _entradasServicio.PorId(id);
        if (entrada == null) return NotFound();

        var empresa = await _sucursalesServicio.PorId();

        if (empresa == null) return BadRequest("No hay configuración de empresa.");

        QuestPDF.Settings.License = LicenseType.Community;

        var documento = new EntradaMercanciaDocumento(entrada, empresa);
        var pdf = documento.GeneratePdf();

        return File(pdf, "application/pdf");
    }
}
