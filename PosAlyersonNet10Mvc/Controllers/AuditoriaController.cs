using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Auditoría", area: "Administracion", orden: 4)]
public class AuditoriaController : BaseController
{
    private readonly IAuditoriasApp _auditoria;

    public AuditoriaController(IAuditoriasApp auditoria)
    {
        _auditoria = auditoria;
    }

    [HttpGet]
    public IActionResult Index() => View();


    [HttpPost]
    public async Task<IActionResult> Todos(
        DtParameters dtParameters,
        string? fechaDesde = null,
        string? fechaHasta = null,
        string? accion = null,
        string? entidad = null)
    {
        return Json(await _auditoria.GetAllQueryAsync(dtParameters, fechaDesde, fechaHasta, accion, entidad));
    }


    [HttpGet]
    public async Task<IActionResult> VerDetalle(Guid id)
    {
        var detalle = await _auditoria.GetByIdAsync(id);
        if (detalle == null) return NotFound();
        return View(detalle);
    }


    [HttpGet]
    public async Task<IActionResult> EntidadesDisponibles()
        => Json(await _auditoria.GetEntidadesDistintiasAsync());
}
