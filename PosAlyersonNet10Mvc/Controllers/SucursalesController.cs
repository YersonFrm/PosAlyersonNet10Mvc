using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Share.ViewsModels.Admin;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Controllers;

[Authorize]
[ControllerDisplayName("Sucursales", "Administracion", 3)]
public class SucursalesController : BaseController
{
    private readonly ISucursalesApp _sucursales;

    public SucursalesController(ISucursalesApp sucursal)
    {
        _sucursales = sucursal;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _sucursales.GetAllQueryAsync(dtParameters));

    [HttpGet]
    public async Task<IActionResult> TodasParaFiltro()
    {
        var sucursales = await _sucursales.GetAllAsync(false);

        return Json(sucursales.ToSelectList(
                    text: s => s.Nombre + (s.EsPrincipal ? " ⭐" : ""),
                    value: s => s.Id.ToString(),
                    conIndice: true));
    }

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        var viewmodel = new SucursalesViewModel { Estado = true };

        if (Id != Guid.Empty)
        {
            viewmodel = await _sucursales.GetByIdAsync(Id);
            if (viewmodel is null) return NotFound();
        }

        return View(viewmodel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(SucursalesViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _sucursales.AddAsync(viewmodel)
            : await _sucursales.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }
}
