using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;
using PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Models._4.__ViewsModels;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Controllers;

[ControllerDisplayName("Usuarios", "Administracion", 1)]
public class UsuariosController : BaseController
{
    private readonly IUsuariosApp _usuariosServicios;
    private readonly IRolApp _rolesServicios;
    private readonly ISessionServicios _session;
    private readonly ISucursalesApp _sucursales;
    public UsuariosController(IUsuariosApp usuariosServicios,
                              IRolApp rolesServicios,
                              ISessionServicios session,
                              ISucursalesApp sucursales)
    {
        _usuariosServicios = usuariosServicios;
        _rolesServicios = rolesServicios;
        _session = session;
        _sucursales = sucursales;
    }


    [HttpGet]
    [AllowAnonymous]
    public IActionResult login() => View(new LoginViewModel());


    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        // Sin residuos de otro usuario en el mismo navegador (IsVendedor, SucursalActiva…)
        HttpContext.Session.Clear();

        var resultado = await _usuariosServicios.Login(model.UserName, model.PassWord, model.Recordar);

        if (!resultado.IsValid)
        {
            foreach (var item in resultado.Errors)
                ModelState.AddModelError("Login", item.ErrorMessage);
            return View(model);
        }

        if (_session.ObtenerSucursalesIdAsignadas().Count > 1 || _session.IsSuperAdmin)
        {
            return Redirect("/Home/SeleccionarSucursal");
        }

        var r = await _sucursales.ActivarSucursalAsync(_session.ObtenerSucursalId());

        if (!r.IsValid)
        {
            TempData["ErrorMensaje"] = r.Errors.First().ErrorMessage;
            TempData["ErrorTipo"] = "Sucursal no válida";
            TempData["ErrorStatusCode"] = 403;
            return Redirect("/Home/Error");
        }

        return r.Data!.EsVendedor
            ? RedirectToAction("NuevaVenta", "Ventas", new { area = "Ventas" })
            : Redirect("/Home/Index");

    }


    [HttpGet]
    public IActionResult Index() => View();


    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json( await _usuariosServicios.GetAllQueryAsync(dtParameters));


    [HttpGet]
    public async Task<IActionResult> TodosRoles()
    {
        var roles = await _rolesServicios.GetAllAsync();
        return Json(
            new
            {
                data = roles
                .Where(x => x.Estado)
                .Select((x, index) => new SelectListItem()
                {
                    Text = $"{index + 1}.- {x.Name}",
                    Value = x.Id.ToString()
                })
            });

    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSession()
    {
        if (_session.IsAutenticated())
        {
            await _usuariosServicios.CerrarSession();
            _session.BorrarSession();
        }

        return Json(new { redirectUrl = "/Usuarios/login" });
    }


    #region CREAR USAURIOS

    [HttpGet]
    public async Task<IActionResult> CrearUsuario(string param = "")
    {
        CrearUsuarioViewModel viewmodel = new()
        {
            NombreCompleto = param
        };

        var roles = await _rolesServicios.GetAllAsync();

        viewmodel.Roles = roles.ToSelectList(
            text: p => p.Name,
            value: p => p.Id.ToString(),
            conIndice: true);

        var sucursales = await _sucursales.GetAllAsync(sinFiltro: false);

        viewmodel.ListaSucursales = sucursales.ToSelectList(
            text: p => p.Nombre + (p.EsPrincipal ? " ⭐" : ""),
            value: p => p.Id.ToString(),
            conIndice: true);

        // Controlador (GET de Crear y Editar), antes de devolver la vista
        viewmodel.PermisosConcedibles = _session.IsSuperAdmin
            ? PermisosEspeciales.Todos.Select(p => p.Value).ToList()
            : PermisosEspeciales.Todos.Where(p => _session.TienePermisoEspecial(p.Value)).Select(p => p.Value).ToList();

        return View(viewmodel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearUsuario(CrearUsuarioViewModel model)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);
        return CustomResponse(await _usuariosServicios.AddAsync(model));
    }

    #endregion

    #region EDITAR USUARIO

    [HttpGet]
    public async Task<IActionResult> EditarUsuario(Guid Id)
    {
        EditarUsuarioViewModel? viewmodel = new();

        if (Id == Guid.Empty)
        {
            return NotFound();
        }

        viewmodel = await _usuariosServicios.GetById(Id);

        if (viewmodel == null)
        {
            return BadRequest();
        }

        var roles = await _rolesServicios.GetAllAsync();

        viewmodel.Roles = roles.ToSelectList(
            text: p => p.Name,
            value: p => p.Id.ToString(),
            conIndice: true);

        var sucursales = await _sucursales.GetAllAsync(sinFiltro: false);

        viewmodel.ListaSucursales = sucursales.ToSelectList(
            text: p => p.Nombre + (p.EsPrincipal ? " ⭐" : ""),
            value: p => p.Id.ToString(),
            conIndice: true);

        viewmodel.SucursalesAsignadas = await _usuariosServicios.GetSucursalesAsignadas(Id);
        viewmodel.PermisosEspeciales = await _usuariosServicios.GetClaimsEspeciales(Id);

        viewmodel.PermisosConcedibles = _session.IsSuperAdmin
                ? PermisosEspeciales.Todos.Select(p => p.Value).ToList()
                : PermisosEspeciales.Todos.Where(p => _session.TienePermisoEspecial(p.Value)).Select(p => p.Value).ToList();


        return View(viewmodel);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarUsuario(EditarUsuarioViewModel model)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);
        return CustomResponse(await _usuariosServicios.UpdateAsync(model));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetearClave(Guid Id)
        => CustomResponse(await _usuariosServicios.ResetearClave(Id));


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DesbloquearAndBloqeuar(Guid Id)
    => CustomResponse(await _usuariosServicios.BloquearUsuario(Id));


    #endregion

    #region MI PERFIL

    [HttpGet]
    public async Task<IActionResult> MiPerfil()
    {
        var viewmodel = await _usuariosServicios.GetMyProfileById(); //el id se busca en la cookie
        if (viewmodel is null) return NotFound();

        return View(viewmodel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MiPerfil(MiPerfilViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = await _usuariosServicios.UpdateMyProfileAsync(viewmodel);
        return CustomResponse(resultado);
    }

    #endregion
}
