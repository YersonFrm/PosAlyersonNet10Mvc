using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Helpers;
using PosAyG.Share.ViewsModels;
using System.Diagnostics;

namespace PosAlyersonNet10Mvc.Controllers;

[ControllerDisplayName("Inicio", orden: 0)]
public class HomeController : BaseController
{
    private readonly IVentasApp _ventasApp;
    private readonly IProductosApp _productosApp;
    private readonly ISessionServicios _sessionServicios;
    private readonly ISucursalesApp _sucursalesApp;
    private readonly ICajasApp _cajasApp;

    public HomeController(IVentasApp ventasApp,
                          IProductosApp productosApp,
                          ISessionServicios sessionServicios,
                          ISucursalesApp sucursalesApp,
                          ICajasApp cajasApp)
    {
        _ventasApp = ventasApp;
        _productosApp = productosApp;
        _sessionServicios = sessionServicios;
        _sucursalesApp = sucursalesApp;
        _cajasApp = cajasApp;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var esSuperAdmin = _sessionServicios.IsSuperAdmin;
        var tienePermiso = _sessionServicios.PuedeGestionarSucursales;

        // ← Select de sucursales solo si tiene permiso
        if (esSuperAdmin || tienePermiso)
        {
            var sucursales = await _sucursalesApp.GetAllAsync(false);
            ViewBag.Sucursales = sucursales.Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Nombre + (s.EsPrincipal ? " ⭐" : "")
            });
        }

        ViewBag.MostrarSelectorSucursal = esSuperAdmin || tienePermiso;
        return View();
    }


    [HttpGet]
    public IActionResult Privacy() => View();


    [HttpGet]
    public async Task<IActionResult> ObtenerDatos(int mes, int anio, Guid? sucursalId = null)
    {
        var desde = new DateTime(anio, mes, 1);
        var hasta = desde.AddMonths(1).AddSeconds(-1);

        // ← Determinar sucursal a filtrar
        Guid? filtroSucursal = null;
        if (sucursalId.HasValue && sucursalId != Guid.Empty)
        {
            filtroSucursal = sucursalId.Value;
        }
        // Ventas del período
        var ventas = await _ventasApp.GetAllAsync(
            desde.ToString("yyyy-MM-dd"),
            hasta.ToString("yyyy-MM-dd"),
            sucursalId: filtroSucursal
        );

        var ventasCompletadas = ventas.Where(x => x.Estado == VentasEstadoEnum.Completada);

        // Productos con stock bajo
        var productosBajoStock = await _productosApp.GetProductosBajosStock(filtroSucursal);

        // Cajas abiertas
        var cajasAbiertas = await _cajasApp.GetCajasAbiertasAsync(filtroSucursal);

        // Ventas por día para la gráfica
        var ventasPorDia = ventasCompletadas
            .GroupBy(x => x.Fecha.Day)
            .Select(g => new
            {
                dia = g.Key,
                total = g.Sum(x => x.Total)
            })
            .OrderBy(x => x.dia)
            .ToList();

        // Ventas por método de pago
        var ventasPorMetodo = ventasCompletadas
            .GroupBy(x => x.MetodoPago)
            .Select(g => new
            {
                metodo = g.Key,
                total = g.Sum(x => x.Total),
                cantidad = g.Count()
            })
            .ToList();

        // Últimas 10 ventas
        var ultimasVentas = ventasCompletadas
            .OrderByDescending(x => x.Fecha)
            .Take(10)
            .Select(x => new
            {
                x.Folio,
                x.Fecha,
                x.NombreCliente,
                x.MetodoPago,
                x.Total,
                x.NombreSucursal
            });

        var dashboard = new
        {
            // KPIs
            totalVentas = ventasCompletadas.Sum(x => x.Total),
            cantidadVentas = ventasCompletadas.Count(),
            totalDescuentos = ventasCompletadas.Sum(x => x.Descuento),
            ventasAnuladas = ventas.Count(x => x.Estado == VentasEstadoEnum.Anulada),

            // Gráficas
            ventasPorDia,
            ventasPorMetodo,

            // Tablas
            ultimasVentas,
            productosBajoStock,
            cajasAbiertas
        };

        return CustomResponse(dashboard);
    }
    
    
    [HttpGet]
    public async Task<IActionResult> SeleccionarSucursal()
    {
        // OBTENEMOS TODAS LA SUCURSALES
        var sucursalesdB = await _sucursalesApp.GetAllAsync();

        // SI ES SUPER ADMIN, ENVIAMOS TODAS LA SUCURSALES
        if (_sessionServicios.IsSuperAdmin) return View(sucursalesdB);

        // PROCESO SI NO ES SUPER ADMIN
        var asignadas = _sessionServicios.ObtenerSucursalesIdAsignadas();

        if (asignadas.Count == 0) return Redirect("/Home/Error");

        // Si solo tiene 1 redirigir directo
        if (asignadas.Count == 1) return await ActivarYRedirigir(asignadas[0]);

        var sucursalesAsignadas = sucursalesdB
            .Where(s => asignadas.Contains(s.Id))
            .ToList();

        Guid? cajaId = _sessionServicios.ObtenerCajaId();

        if (cajaId.HasValue && cajaId.Value != Guid.Empty)
        {
            var cajadb = await _cajasApp.GetByIdAsyncWithOutFilter(cajaId.Value);

            if (cajadb != null)
            {
                ViewBag.CajaSucursalId = cajadb.SucursalId;
                ViewBag.Estado = cajadb.Estado.ToString();
            }
        }

        return View(sucursalesAsignadas);
    }


    [HttpPost]
    [Authorize]
    public Task<IActionResult> SeleccionarSucursal(Guid sucursalId) 
        => ActivarYRedirigir(sucursalId);



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerFeature>();

        // ← Si viene de una excepción real, usa eso; si no, intenta TempData
        var mensajeTemp = TempData["ErrorMensaje"] as string;
        var tipoTemp = TempData["ErrorTipo"] as string;
        var codigoTemp = TempData["ErrorStatusCode"] as int?;

        var modelo = new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = codigoTemp ?? statusCode ?? 500,
            Mensaje = mensajeTemp ?? exceptionFeature?.Error?.Message ?? statusCode switch
            {
                404 => "La página que buscas no existe.",
                403 => "No tienes permiso para acceder aquí.",
                _ => "Ocurrió un error inesperado."
            },
            TipoError = tipoTemp ?? exceptionFeature?.Error?.Message ?? statusCode switch
            {
                404 => "Página no encontrada",
                403 => "Sin permiso",
                _ => "Ocurrió un error inesperado."
            }
        };

        return View(modelo);
    }


    //METODOS PRIVADOS
    private async Task<IActionResult> ActivarYRedirigir(Guid sucursalId)
    {
        var r = await _sucursalesApp.ActivarSucursalAsync(sucursalId);

        if (!r.IsValid)
        {
            TempData["ErrorMensaje"] = r.Errors.First().ErrorMessage;
            TempData["ErrorTipo"] = "Sucursal no válida";
            TempData["ErrorStatusCode"] = 403;
            return Redirect("/Home/Error");
        }

        return r.Data!.EsVendedor
            ? RedirectToAction("NuevaVenta", "Ventas", new { area = "Ventas" })
            : Redirect("/Home/Index");
    }


}
