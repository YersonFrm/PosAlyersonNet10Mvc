using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Reportes.Cajas;
using PosAyG.Share.Ventas.Movimientos;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Ventas.Controllers;

[ControllerDisplayName("Movimientos", area: "Ventas")]
public class MovimientosCajaController : BaseController
{
    private readonly ICajasApp _cajas;
    private readonly ISucursalesApp _sucursalServicio;
    private readonly ISessionServicios _sessionServicios;

    public MovimientosCajaController(
        ICajasApp cajas,
        ISucursalesApp sucursalServicio,
        ISessionServicios session)
    {
        _cajas = cajas;
        _sucursalServicio = sucursalServicio;
        _sessionServicios = session;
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
                                           Guid? cajaId = null,
                                           string? tipo = null,
                                           Guid? sucursalId = null)
        => Json(await _cajas.GetAllQueryMovimientosAsync(dtParameters, fechaDesde, fechaHasta, cajaId, tipo, sucursalId));

    [HttpGet]
    public async Task<IActionResult> Resumen(string? fechaDesde = null,
                                             string? fechaHasta = null,
                                             Guid? cajaId = null,
                                             string? tipo = null,
                                             Guid? sucursalId = null)
    {
        var movimientos = await _cajas.GetAllMovimientosAsync(fechaDesde, fechaHasta, cajaId, tipo, sucursalId);

        return Json(new
        {
            exito = true,
            data = new
            {
                totalEntradas = movimientos.Where(x => x.Tipo == "Entrada").Sum(x => x.Monto),
                totalSalidas = movimientos.Where(x => x.Tipo == "Salida").Sum(x => x.Monto),
                totalMovimientos = movimientos.Count()
            }
        });
    }

    [HttpGet]
    public async Task<IActionResult> ExportarExcel(string? fechaDesde = null,
                                                   string? fechaHasta = null,
                                                   Guid? cajaId = null,
                                                   Guid? sucursalId = null,
                                                   string? tipo = null)
    {

        bool esReporteMultiple = false;

        var tienePermisoTodas = _sessionServicios.IsSuperAdmin
             || _sessionServicios.ObtenerSucursalesIdAsignadas().Count > 1;

        if (tienePermisoTodas)
        {
            if (!sucursalId.HasValue)
            {
                esReporteMultiple = true;
            }
        }
        var sucursales = await _sucursalServicio.GetAllAsync();

        var movimientos = await _cajas.GetAllMovimientosAsync(fechaDesde,
                                                              fechaHasta,
                                                              cajaId,
                                                              tipo,
                                                              esReporteMultiple
                                                               ? null
                                                               : sucursalId!.Value);

        var exportar = ExportarCajasExcel.MovimientoCajaExcel(sucursales,
                                                              movimientos,
                                                              esReporteMultiple,
                                                              fechaDesde,
                                                              fechaHasta);



        return File(exportar.Item1.ToArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"{exportar.Item2}.xlsx");
    }



    [HttpGet]
    public async Task<IActionResult> ExportarPdf(string? fechaDesde = null,
                                                 string? fechaHasta = null,
                                                 Guid? cajaId = null,
                                                 Guid? sucursalId = null,
                                                 string? tipo = null)
    {
        bool esReporteMultiple = false;

        var tienePermisoTodas = _sessionServicios.IsSuperAdmin
             || _sessionServicios.ObtenerSucursalesIdAsignadas().Count > 1;

        if (tienePermisoTodas)
        {
            if (!sucursalId.HasValue)
            {
                esReporteMultiple = true;
            }
        }

        var movimientos = await _cajas.GetAllMovimientosAsync(fechaDesde, fechaHasta, cajaId, tipo, sucursalId);
        var sucursales = await _sucursalServicio.GetAllAsync();

        QuestPDF.Settings.License = LicenseType.Community;

        var pdf = new ExportarCajasPDF(movimientos,
                               esReporteMultiple 
                                    ? sucursales 
                                    : sucursales.Where(x => x.Id == sucursalId),
                               fechaDesde,
                               fechaHasta,
                               esReporteMultiple).GeneratePdf();

        var nombreArchivo = esReporteMultiple
            ? $"{DateTime.Today:yyyy-MM-dd}-Reporte-Movimientos-Todas-Sucursales.pdf"
            : $"{DateTime.Today:yyyy-MM-dd}-Reporte-Movimientos-{sucursales?.First().Nombre}.pdf";

        return File(pdf, "application/pdf", nombreArchivo);
    }

}
