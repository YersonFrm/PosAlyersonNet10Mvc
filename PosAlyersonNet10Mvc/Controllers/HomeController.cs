using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PosAyG.Share.ViewsModels;
using System.Diagnostics;

namespace PosAlyersonNet10Mvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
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
