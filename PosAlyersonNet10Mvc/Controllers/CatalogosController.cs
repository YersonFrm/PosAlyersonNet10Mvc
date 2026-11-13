using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;

namespace PosAlyersonNet10Mvc.Controllers;

public record ItemCatalogo(Guid Value, string Text, string? Group = null);

public class CatalogosController : BaseController
{
    private readonly IProveedoresApp _proveedoresApp;

    public CatalogosController(IProveedoresApp proveedoresApp)
    {
        _proveedoresApp = proveedoresApp;
    }

    [HttpGet, RequierePermiso("proveedores_ver")]
    public async Task<IActionResult> GetAllProveedores()
        => CustomResponse((await _proveedoresApp.GetAllAsync())
                                                .Select(p => new ItemCatalogo(p.Id, p.RazonSocial)));

}
