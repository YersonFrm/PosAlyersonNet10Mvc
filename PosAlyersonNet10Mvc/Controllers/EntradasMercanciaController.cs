using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Reportes.EntradasMercancias;
using PosAyG.Share.ViewsModels.Inventario;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Entradas", "Inventario", 3)]
public class EntradasMercanciaController : BaseController
{
    private readonly IEntradaMercanciasApp _entradasServicio;
    private readonly ISucursalesApp _sucursalesServicio;
    private readonly IProveedoresApp _proveedoresServicio;
    private readonly IProductosApp _productosServicio;
    private readonly IProductoSucursalesApp _productosServicioSucursal;
    private readonly ISessionServicios _session;

    public EntradasMercanciaController(
        IEntradaMercanciasApp entradas,
        IProveedoresApp proveedores,
        IProductosApp productos,
        ISucursalesApp sucursales,
        ISessionServicios session,
        IProductoSucursalesApp productosSucursal)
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
        => Json(await _entradasServicio.GetAllQueryAsync(dtParameters, sucursalId, fechaDesde, fechaHasta));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        EntradaMercanciaViewModel viewmodel = new()
        {
            Fecha = DateTime.Now,
            Estado = EntradaMercanciaEstadoEnum.Borrador.ToString(),
            SucursalId = _session.ObtenerSucursalId(),
            UsuarioId = _session.ObtenerUserId(),            
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _entradasServicio.GetByIdAsync(Id);

            if (viewmodel is null) return NotFound();
        }

        //SI TIENE LOS PERMISOS PUEDE ELEGIR ENTRE SUCURSALES
        if (_session.PuedeGestionarSucursales)
        {
            viewmodel.MostrarSucursales = true;
        }

        viewmodel.ListaProveedores = EnumsSelectListItems.ItemSembrado(viewmodel.ProveedorId, viewmodel.NombreProveedor);
        viewmodel.ListaSucursales = EnumsSelectListItems.ItemSembrado(viewmodel.SucursalId, viewmodel.NombreSucursal);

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
            ? await _entradasServicio.AddAsync(viewmodel)
            : await _entradasServicio.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirmar(Guid id)
    {
        var resultado = await _entradasServicio.ConfirmarAsync(id);
        return CustomResponse(resultado);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Reabrir(Guid id)
    {
        return CustomResponse(await _entradasServicio.ReabrirAsync(id));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(Guid id)
    {
        var resultado = await _entradasServicio.InactivateAsync(id);
        return CustomResponse(resultado);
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
    public async Task<IActionResult> ExportarFactura(Guid id)
    {
        var entrada = await _entradasServicio.GetByIdAsync(id);
        if (entrada == null) return NotFound();

        var empresa = await _sucursalesServicio.GetByIdAsync(_session.ObtenerSucursalId());

        if (empresa == null) return BadRequest("No hay configuración de empresa.");

        QuestPDF.Settings.License = LicenseType.Community;

        var documento = new ExportarEntradaFactura(entrada, empresa);
        var pdf = documento.GeneratePdf();

        return File(pdf, "application/pdf");
    }
}
