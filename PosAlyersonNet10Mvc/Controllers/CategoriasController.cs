using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Categorias", "Inventario", 4)]
public class CategoriasController : BaseController
{
    private readonly ICategoriasApp _categorias;

    public CategoriasController(ICategoriasApp categorias)
    {
        _categorias = categorias;
    }

    [HttpGet]
    public IActionResult Index()
      => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _categorias.GetAllQueryAsync(dtParameters));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param = "")
    {
        CategoriasViewModel? viewmodel = new()
        {
            Nombre = param
        };
        var todasCategorias = await _categorias.GetAllAsync();

        if (Id != Guid.Empty)
        {
            viewmodel = await _categorias.GetByIdAsync(Id);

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
            ? await _categorias.AddAsync(viewmodel)
            : await _categorias.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }

    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
    => CustomResponse(await _categorias.InactivateAsync(Id));

}
