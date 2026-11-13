using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Reportes.Cotizaciones;
using PosAyG.Share.Ventas.Cotizaciones;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Ventas.Controllers;

[Authorize]
[ControllerDisplayName("Cotizaciones", "Ventas")]
public class CotizacionesController : BaseController
{
    private readonly ICotizacionesApp _cotizaciones;
    private readonly IProductosApp _productoSucursales;
    private readonly IClienteApp _clientesServicios;
    private readonly ISucursalesApp _sucursales;
    private readonly ISessionServicios _session;

    public CotizacionesController(
        ICotizacionesApp cotizaciones,
        IProductosApp productoSucursales,
        IClienteApp clientes,
        ISucursalesApp sucursales,
        ISessionServicios session)
    {
        _cotizaciones = cotizaciones;
        _productoSucursales = productoSucursales;
        _clientesServicios = clientes;
        _sucursales = sucursales;
        _session = session;
    }

    [HttpGet]
    public IActionResult Index() => View();


    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters, Guid? sucursalId = null)
        => Json(await _cotizaciones.GetAllQueryAsync(dtParameters, sucursalId));


    [HttpGet]
    public async Task<IActionResult> AceptadasPorSucursal()
    {
        //EN CASO DE QUE TENGA VARIAS SUCRUSALES ASIGNADA,
        //ELEGIMOS LA QUE EL SELECCIONO.
        var sucursalId = _session.ObtenerSucursalId();
        var cotizaciones = await _cotizaciones.GetAllAceptadaBySucursalIdAsync(sucursalId);
        return Json(cotizaciones);
    }


    [HttpGet]
    public async Task<IActionResult> ObtenerItemsParaVenta(Guid id)
    {
        var cotizacion = await _cotizaciones.GetByIdAsync(id);
        if (cotizacion == null) return NotFound();

        var clientedb = await _clientesServicios.GetAllAsync();
        var clientejs = clientedb.Where(x => x.Id == cotizacion.ClienteId)
            .Select(c => new
            {
                id = c.Id,
                nombre = c.Nombre,
                rncCedula = c.RncCedula,
                telefono = c.Telefono
            })
            .FirstOrDefault();

        var items = cotizacion.Detalles.Select(d => new
        {
            productoSucursalId = d.ProductoSucursalId,
            productoId = d.ProductoId,
            nombre = d.NombreProducto,
            cantidad = d.Cantidad,
            precioUnitario = d.PrecioUnitario,
            precioOriginal = d.PrecioUnitario,
            itbis = d.Itbis,
            montoItbis = d.MontoItbis
        });

        return Json(new
        {
            clientejs,
            items,
            cotizacionId = cotizacion.Id
        });
    }


    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        var viewmodel = new CotizacionesViewModel();

        if (Id != Guid.Empty)
        {
            viewmodel = await _cotizaciones.GetByIdAsync(Id);
            if (viewmodel is null) return NotFound();
        }

        // ← Clientes para el select
        var clientes = await _clientesServicios.GetAllAsync();
        viewmodel.ListaClientes = clientes.ToSelectList(
            text: c => c.Nombre,
            value: c => c.Id.ToString(),
            conIndice: false);

        // ← Sucursales asignadas al usuario (o todas si SuperAdmin)
        var sucursales = await _sucursales.GetAllAsync(sinFiltro: false);

        if (sucursales.Count() > 1)
        {
            viewmodel.ListaSucursales = sucursales.ToSelectList(
                text: s => s.Nombre + (s.EsPrincipal ? " ⭐" : ""),
                value: s => s.Id.ToString(),
                conIndice: false);
        }
        else
        {
            viewmodel.SucursalId = _session.ObtenerSucursalId();
        }

        return View(viewmodel);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(CotizacionesViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = await _cotizaciones.AddAsync(viewmodel);
        return CustomResponse(resultado);
    }


    [HttpGet]
    public async Task<IActionResult> ProductosPorSucursal(Guid sucursalId)
    {
        var productos = await _productoSucursales.GetProductosSucursaleBySucursalId(sucursalId);
        return Json(productos.Select(p => new
        {
            id = p.Id,
            productoId = p.ProductoId,
            nombre = p.NombreProducto,
            precioVenta = p.PrecioVenta,
            itbis = p.Itbis,
            stockActual = p.StockActual
        }));
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(Guid id, string estado)
    {
        var resultado = await _cotizaciones.CambioEstadoAsync(id, estado);
        return CustomResponse(resultado);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConvertirAVenta(Guid id)
    {
        var resultado = await _cotizaciones.ConvertirAVentaByCotizacionIdAsync(id);

        if (!resultado.IsValid)
            return Json(new { success = false, mensaje = resultado.Errors.First().ErrorMessage });

        return Json(new { success = true, mensaje = "Cotización convertida a venta exitosamente.", ventaId = resultado.Data });
    }


    [HttpGet]
    public async Task<IActionResult> VerPdf(Guid id)
    {
        var cotizacion = await _cotizaciones.GetByIdAsync(id);
        if (cotizacion == null) return NotFound();

        var sucursal = await _sucursales.GetByIdAsync(cotizacion.SucursalId);

        QuestPDF.Settings.License = LicenseType.Community;
        var pdf = new ExportarCotizacionesPDF(cotizacion, sucursal).GeneratePdf();

        return File(pdf, "application/pdf", $"{cotizacion.Folio}.pdf");
    }
}
