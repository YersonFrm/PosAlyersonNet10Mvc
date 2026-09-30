using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;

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
        var data = alertas.Select(a => new
        {
            a.Id,
            tipo = a.Tipo.ToString(),
            a.Mensaje,
            a.Icono,
            a.Color,
            a.Url,
            fecha = a.FechaCreacion.ToString("dd/MM/yyyy HH:mm")
        }).ToList();

        return CustomResponse(new
        {
            total = data.Count,
            alertas = data
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarLeida(Guid id)
    {
        await _alertas.MarcarAlertaLeida(id);
        return CustomResponse<object?>(null, "Alerta marcada como leída.");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarcarTodasLeidas()
    {
        await _alertas.MarcarTodasAlertasLeidas();
        return CustomResponse<object?>(null, "Todas las alertas marcadas como leídas.");
    }
}
