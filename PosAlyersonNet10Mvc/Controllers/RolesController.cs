using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Request.Roles;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Controllers;

[Authorize]
[ControllerDisplayName("Permisos", "Administracion", 2)]
public class RolesController : BaseController
{
    private readonly IRolApp _roles;
    private readonly ControllerDiscovery _menuController;

    public RolesController(IRolApp roles,
                           ControllerDiscovery menuController)
    {
        _roles = roles;
        _menuController = menuController;
    }

    [HttpGet]
    public IActionResult Index() => View();


    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _roles.GetAllQueryAsync(dtParameters));


    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param = "")
    {
        RolesViewModel viewmodel = new()
        {
            Name = param
        };
        var permisosViewModel = _menuController.ObtenerControladores().ToList();

        if (Id != Guid.Empty)
        {
            viewmodel = await _roles.GetById(Id);
            viewmodel.Modulos = new List<ControllerAccionesRequest>();

            if (viewmodel == null)
            {
                return NotFound();
            }

            var permisoDb = await _roles.GetRolesClaims(Id);

            foreach (var modulos in permisosViewModel)
            {
                var moduloController = modulos.NombreController.Replace("Controller", string.Empty);

                if (permisoDb.Any(x => x.ClaimType == modulos.NombreController))
                {
                    modulos.Permisos.Ver =
                        permisoDb.Any(x => x.ClaimValue == $"{moduloController}_ver")
                            ? $"{moduloController}_ver"
                            : "";

                    modulos.Permisos.Crear =
                        permisoDb.Any(x => x.ClaimValue == $"{moduloController}_crear")
                            ? $"{moduloController}_crear"
                            : "";

                    modulos.Permisos.Editar =
                        permisoDb.Any(x => x.ClaimValue == $"{moduloController}_editar")
                            ? $"{moduloController}_editar"
                            : "";

                    modulos.Permisos.Desactivar =
                        permisoDb.Any(x => x.ClaimValue == $"{moduloController}_desactivar")
                            ? $"{moduloController}_desactivar"
                            : "";
                }
            }

        }
        viewmodel.Modulos = permisosViewModel;
        return View(viewmodel);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(RolesViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _roles.AddAsync(viewmodel)
            : await _roles.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _roles.DesactivateAsync(Id));

}
