using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Servicios;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Alertas", "Administracion", 4, visible: false)]
public class AlertasController : BaseController
{
    private readonly IAlertasApp _alertas;

    public AlertasController(IAlertasApp alertas)
    {
        _alertas = alertas;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerNoLeidas()
    {
        var alertas = await _alertas.GetAlertasNoLeidas();
        var total = alertas.Count();

        var data = alertas.Select(a => new
        {
            a.Id,
            tipo = a.Tipo.ToString(),
            a.Mensaje,
            a.Icono,
            a.Color,
            a.Url,
            fecha = a.FechaCreacion.ToString("dd/MM/yyyy HH:mm")
        });

        return Json(new { exito = true, total, data });
    }

    //[HttpPost, ValidateAntiForgeryToken]
    //public async Task<IActionResult> MarcarLeida(Guid id)
    //{
    //    await _alertas.MarcarLeida(id);
    //    return Json(new { exito = true });
    //}

    //[HttpPost, ValidateAntiForgeryToken]
    //public async Task<IActionResult> MarcarTodasLeidas()
    //{
    //    await _alertas.MarcarTodasLeidas();
    //    return Json(new { exito = true });
    //}
}
