using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Ventas;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Cajas.Controllers;

[Authorize]
[ControllerDisplayName("Cajas", "Ventas")]
public class CajasController : BaseController
{
    private readonly ICajasApp _cajas;
    private readonly IUsuariosApp _usuarios;
    private readonly ISessionServicios _session;
    private readonly ISucursalesApp _sucursales;

    public CajasController(ICajasApp cajas,
                           IUsuariosApp usuarios,
                           ISessionServicios session,
                           ISucursalesApp sucursales)
    {
        _cajas = cajas;
        _usuarios = usuarios;
        _session = session;
        _sucursales = sucursales;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters, Guid? sucursalId = null)
        => Json(await _cajas.GetAllQueryAsync(dtParameters, sucursalId));

    [HttpGet]
    public async Task<IActionResult> TodosUsuarios()
    {
        var usuarios = await _usuarios.GetAllAsync();
        return Json(
            new
            {
                data = usuarios.Select((x, index) => new SelectListItem()
                {
                    Text = $"{index + 1}.- {x.Nombre} {x.Apellido}",
                    Value = x.Id.ToString()
                })
            });
    }

    [HttpGet]
    public async Task<IActionResult> TodasParaFiltro()
    {
        var sucursales = await _sucursales.GetAllAsync();

        return Json(sucursales.ToSelectList(
                    text: s => s.Nombre + (s.EsPrincipal ? " ⭐" : ""),
                    value: s => s.Id.ToString(),
                    conIndice: true));
    }

    [HttpGet]

    public async Task<IActionResult> Mantenimiento(Guid Id)
    {
        var esSuperAdmin = _session.IsSuperAdmin;
        var tienePermiso = _session.PuedeGestionarSucursales;

        CajasViewModel? viewmodel = new()
        {
            MostrarSucursales = esSuperAdmin || tienePermiso,
            SucursalId = _session.ObtenerSucursalId()
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _cajas.GetByIdAsync(Id);

            if (viewmodel is null) return NotFound();
            viewmodel.MostrarSucursales = esSuperAdmin || tienePermiso;
        }

        var usuariosdb = await _usuarios.GetAllAsync();
        viewmodel.ListaUsuarios = usuariosdb.ToSelectList(
            text: u => u.Nombre,
            value: u => u.Id.ToString(),
            conIndice: true);

        if (esSuperAdmin || tienePermiso)
        {
            var sucursales = await _sucursales.GetAllAsync(false);
            viewmodel.ListaSucursales = sucursales.ToSelectList(
                text: s => s.Nombre + (s.EsPrincipal ? " ⭐" : ""),
                value: s => s.Id.ToString(),
                conIndice: true);
        }

        return View(viewmodel);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(CajasViewModel viewmodel)
    {
        //if (!ModelState.IsValid) return CustomResponse(ModelState);
        var resultado = viewmodel.Id == Guid.Empty
            ? await _cajas.AddAsync(viewmodel)
            : await _cajas.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _cajas.InactivateAsync(Id));


}
