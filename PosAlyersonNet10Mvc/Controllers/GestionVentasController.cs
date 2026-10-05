using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Reportes.Ventas;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Admin;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Ventas.Controllers;


[Authorize]
[ControllerDisplayName("Gestion", "Ventas")]
public class GestionVentasController : BaseController
{
    private readonly IVentasApp _ventasServicio;
    private readonly ISucursalesApp _sucursales;
    private readonly ISessionServicios _sessionServicio;
    private readonly ICajasApp _cajas;


    public GestionVentasController(IVentasApp ventas,
                                   ISucursalesApp empresa,
                                   ISessionServicios session,
                                   ICajasApp cajas)
    {
        _ventasServicio = ventas;
        _sucursales = empresa;
        _sessionServicio = session;
        _cajas = cajas;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cajas = await _cajas.GetAllQueryAsync();

        ViewBag.Cajas = cajas.Data.ToSelectListAgrupado(
            text: p => p.Nombre,
            value: p => p.Id.ToString(),
            grupo: p => p.NombreSucursal,
            conIndice: true);

        return View();
    }
    
    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters,
                                           string? fechaDesde = null,
                                           string? fechaHasta = null,
                                           string? estado = null,
                                           string? metodoPago = null,
                                           Guid? sucursalId = null,
                                           Guid? cajaId = null)

        => Json(await _ventasServicio.GetAllQueryAsync(dtParameters,
                                                       fechaDesde,
                                                       fechaHasta,
                                                       estado,
                                                       metodoPago,
                                                       sucursalId,
                                                       cajaId));


    [HttpGet]
    public async Task<IActionResult> Resumen(string? fechaDesde = null,
                                             string? fechaHasta = null,
                                             string? estado = null,
                                             string? metodoPago = null,
                                             Guid? sucursalId = null,
                                             Guid? cajaId = null)
    {
        var resumen = await _ventasServicio.GetResumenAsync(fechaDesde,
                                                           fechaHasta,
                                                           estado,
                                                           metodoPago,
                                                           sucursalId,
                                                           cajaId);
        return Json(new { exito = true, data = resumen });
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(Guid id)
    {
        var venta = await _ventasServicio.GetByIdAsync(id);
        if (venta == null) return NotFound();
        return Json(new { exito = true, data = venta });
    }


    [HttpGet]
    public async Task<IActionResult> ExportarPdf(string? fechaDesde = null,
                                                 string? fechaHasta = null,
                                                 string? estado = null,
                                                 string? metodoPago = null,
                                                 Guid? sucursalId = null)
    {
        IEnumerable<SucursalesViewModel> sucursales;
        List<Guid>? sucursalesIds = null;
        bool esReporteMultiple = false;

        if (_sessionServicio.IsSuperAdmin)
        {
            if (sucursalId.HasValue && sucursalId != Guid.Empty)
            {
                var unica = await _sucursales.GetByIdAsync(sucursalId.Value);
                sucursales = unica != null ? new[] { unica } : Enumerable.Empty<SucursalesViewModel>();
                sucursalesIds = new List<Guid> { sucursalId.Value };
            }
            else
            {
                sucursales = await _sucursales.GetAllAsync();
                sucursalesIds = sucursales.Select(x => x.Id).ToList();
                esReporteMultiple = true;
            }
        }
        else
        {
            var propia = await _sucursales.GetByIdAsync();
            sucursales = propia != null ? new[] { propia } : Enumerable.Empty<SucursalesViewModel>();
            sucursalesIds = propia != null ? new List<Guid> { propia.Id } : new List<Guid>();
        }

        var ventas = await _ventasServicio.GetAllQueryAsync(null, fechaDesde, fechaHasta, estado, metodoPago,
            esReporteMultiple 
                ? null
                : sucursalesIds.First());

        QuestPDF.Settings.License = LicenseType.Community;
        var pdf = new ExportarVentasPDF(ventas.Data, sucursales, fechaDesde, fechaHasta, esReporteMultiple).GeneratePdf();

        var nombreArchivo = esReporteMultiple
            ? $"{DateTime.Today:yyyy-MM-dd}-Reporte-Ventas-Todas-Sucursales.pdf"
            : $"{DateTime.Today:yyyy-MM-dd}-Reporte-Ventas-{sucursales.First().Nombre}.pdf";

        return File(pdf, "application/pdf", nombreArchivo);
    }

    [HttpGet]
    public async Task<IActionResult> ExportarExcel(Guid id)
    {
        var venta = await _ventasServicio.GetByIdAsync(id);
        if (venta == null) return NotFound();

        var exportar = ExportarVentasExcel.ExportarExcel(venta);
        
        return File(exportar.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Venta-{venta.Folio}.xlsx");
    }
        
    [HttpGet]
    public async Task<IActionResult> ExportarExcelListado(string? fechaDesde = null,
                                                          string? fechaHasta = null,
                                                          string? estado = null,
                                                          string? metodoPago = null,
                                                          Guid? sucursalId = null)
    {
        List<Guid>? sucursalesIds = null;
        bool esReporteMultiple = false;

        var tienePermisoTodas = _sessionServicio.IsSuperAdmin;

        if (tienePermisoTodas)
        {
            if (sucursalId.HasValue && sucursalId != Guid.Empty)
            {
                sucursalesIds = new List<Guid> { sucursalId.Value };
            }
            else
            {
                var sucursalesdb = await _sucursales.GetAllAsync();
                sucursalesIds = sucursalesdb.Select(x => x.Id).ToList();
                esReporteMultiple = true;
            }
        }
        else
        {
            var propia = await _sucursales.GetByIdAsync();
            sucursalesIds = propia != null ? new List<Guid> { propia.Id } : new List<Guid>();
        }

        var ventas = await _ventasServicio.GetAllQueryAsync(null, fechaDesde, fechaHasta, estado, metodoPago, 
            esReporteMultiple 
            ? null
            : sucursalesIds.First());

        // ── Nombre del archivo con filtros aplicados ───────────────────────────────
        var nombre = esReporteMultiple ? "Ventas-Todas-Sucursales" : $"Ventas";
        if (!string.IsNullOrEmpty(fechaDesde) && !string.IsNullOrEmpty(fechaHasta))
            nombre += $"_{fechaDesde}_al_{fechaHasta}";

        var esportar = ExportarVentasExcel.ExportarListadoExcel(ventas.Data.ToList(), esReporteMultiple);

        return File(esportar.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"{nombre}.xlsx");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular([FromBody] AnularVentaViewModel viewmodel)
    {
        var resultado = await _ventasServicio.InactivateAsync(viewmodel.Id, viewmodel.Motivo);
        return CustomResponse(resultado);
    }
}
