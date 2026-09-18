using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PuntodeVentaAlyersonMVCNetCore10.Herramientas._4.__Filtro;
using PuntodeVentaAlyersonMVCNetCore10.Herramientas._5.__Estaticos;
using PuntodeVentaAlyersonMVCNetCore10.Models._3.__Interfaces;
using PuntodeVentaAlyersonMVCNetCore10.Models._4.__ViewsModels;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Categorias", "Inventario", 4)]
public class CategoriasController : BaseController
{
    private readonly ICategoriasServicios _categorias;

    public CategoriasController(ICategoriasServicios categorias)
    {
        _categorias = categorias;
    }

    [HttpGet]
    public IActionResult Index()
      => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _categorias.Query(dtParameters));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param = "")
    {
        CategoriasViewModel? viewmodel = new()
        {
            Nombre = param
        };
        var todasCategorias = await _categorias.Todos();

        if (Id != Guid.Empty)
        {
            viewmodel = await _categorias.PorId(Id);

            if (viewmodel is null)
            {
                return NotFound();
            }
        }

        viewmodel.ListaCategorias =
            todasCategorias
            .Where(x => x.PadreId == null)
            .ToSelectList(
                text: p => $"{p.Nombre}",
                value: p => p.Id.ToString(),
                conIndice: true);

        return View(viewmodel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(CategoriasViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _categorias.Crear(viewmodel)
            : await _categorias.Actualizar(viewmodel);

        return CustomResponse(resultado);
    }

    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
    => CustomResponse(await _categorias.Desactivar(Id));

}
