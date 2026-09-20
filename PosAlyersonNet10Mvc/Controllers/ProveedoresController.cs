using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Proveedores", "Inventario", 2)]
public class ProveedoresController : BaseController
{
    private readonly IProveedoresApp _proveedores;
    private readonly IEntradaMercanciasApp _entrada;
    public ProveedoresController(IProveedoresApp proveedores, IEntradaMercanciasApp entrada)
    {
        _proveedores = proveedores;
        _entrada = entrada;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _proveedores.GetAllQueryAsync(dtParameters));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param = "")
    {
        var viewmodel = new ProveedoresViewModel()
        {
            RazonSocial = param
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _proveedores.GetByIdAsync(Id);

            if (viewmodel == null)
            {
                return NotFound(new { mensaje = "El proveedor no existe o fue eliminado." });
            }
        }

        return View(viewmodel);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(ProveedoresViewModel viewmodel)
    {
        return viewmodel.Id == Guid.Empty
           ? CustomResponse(await _proveedores.AddAsync(viewmodel))
           : CustomResponse(await _proveedores.UpdateAsync(viewmodel));
    }

    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _proveedores.InactivateAsync(Id));


    //[HttpGet]
    //public async Task<IActionResult> ObtenerHistorialEntradas(Guid proveedorId)
    //{
    //    var entradas = await _entrada.ObtenerPorProveedor(proveedorId);
    //    var proveedor = await _proveedores.GetByIdAsync(proveedorId);

    //    var resumen = new
    //    {
    //        totalEntradas = entradas.Count(x => x.Estado == "Confirmada"),
    //        totalComprado = entradas.Where(x => x.Estado == "Confirmada").Sum(x => x.Total),
    //        entradasAnuladas = entradas.Count(x => x.Estado == "Anulada"),
    //        entradasBorrador = entradas.Count(x => x.Estado == "Borrador"),
    //        ultimaEntrada = entradas.Where(x => x.Estado == "Confirmada")
    //                                   .OrderByDescending(x => x.Fecha)
    //                                   .FirstOrDefault()?.Fecha
    //    };

    //    return Json(new { exito = true, entradas, resumen });
    //}

}

