using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels;
using System.Diagnostics;

namespace PosAlyersonNet10Mvc.Controllers;

public class HomeController : Controller
{

    private readonly ISessionServicios _sessionServicios;
    private readonly ISucursalesApp _sucursalesApp;
    private readonly ICajasApp _cajasApp;

    public HomeController(ISessionServicios sessionServicios, ISucursalesApp sucursalesApp, ICajasApp cajasApp)
    {
        _sessionServicios = sessionServicios;
        _sucursalesApp = sucursalesApp;
        _cajasApp = cajasApp;
    }

    public IActionResult Index() => View(); 

    public IActionResult Privacy() => View();



    [HttpGet]
    public async Task<IActionResult> SeleccionarSucursal()
    {
        var sucursalIds = _sessionServicios.ObtenerSucursalesIdAsignadas();

        // Si solo tiene 1 redirigir directo
        if (sucursalIds.Count == 1)
            return Redirect("/Home/Index");

        var sucursales = await _sucursalesApp.GetAllAsync();

        var lista = sucursales
            .Where(s => sucursalIds.Contains(s.Id))
            .ToList();

        Guid? cajaId = _sessionServicios.ObtenerCajaId();

        if (cajaId.HasValue && cajaId.Value != Guid.Empty)
        {
            var cajadb = await _cajasApp.GetByIdAsync(cajaId.Value);

            if (cajadb != null)
            {
                ViewBag.CajaSucursalId = cajadb.SucursalId;
            }
        }

        return View(lista);
    }

    [HttpPost]
    public async Task<IActionResult> SeleccionarSucursal(Guid sucursalId)
    {
        // Guardar la sucursal seleccionada en la sesión, si es válida
        Guid? cajaId = _sessionServicios.ObtenerCajaId();

        // Guardar la sucursal seleccionada en la sesión
        _sessionServicios.AgregarClaimsSession("SucursalActiva", sucursalId.ToString());

        var nombreSucursal = await _sucursalesApp.GetByIdAsync(sucursalId);

        List<string> listaSucursales = new()
        {
            nombreSucursal?.Nombre ?? "SIN SUCURSAL"
        };

        _sessionServicios.AgregarClaimsSession("NombreSucursal", listaSucursales);

        // Validar si la caja seleccionada pertenece a la sucursal seleccionada
        if (cajaId.HasValue && cajaId.Value != Guid.Empty)
        {
            var cajadb = await _cajasApp.GetByIdAsync(cajaId.Value);

            if (cajadb != null && cajadb.SucursalId == sucursalId)
            {
                _sessionServicios.AgregarClaimsSession("IsVendedor", true);
                return RedirectToAction("NuevaVenta", "Ventas", new { area = "Ventas" });
            }
        }

        _sessionServicios.AgregarClaimsSession("IsVendedor", false);
        return Redirect("/Home/Index");
    }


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

}
