using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Proveedores", "Inventario", 2)]
public class ProveedoresController : BaseController
{
    private readonly IProveedoresServicios _proveedores;
    private readonly IEntradaMercanciaServicios _entrada;
    public ProveedoresController(IProveedoresServicios proveedores, IEntradaMercanciaServicios entrada)
    {
        _proveedores = proveedores;
        _entrada = entrada;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _proveedores.Querys(dtParameters));

    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param = "")
    {
        var viewmodel = new ProveedoresViewModel()
        {
            RazonSocial = param
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _proveedores.PorId(Id);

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
           ? CustomResponse(await _proveedores.Crear(viewmodel))
           : CustomResponse(await _proveedores.Actualizar(viewmodel));
    }

    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _proveedores.Desactivar(Id));


    [HttpGet]
    public async Task<IActionResult> ObtenerHistorialEntradas(Guid proveedorId)
    {
        var entradas = await _entrada.ObtenerPorProveedor(proveedorId);
        var proveedor = await _proveedores.PorId(proveedorId);

        var resumen = new
        {
            totalEntradas = entradas.Count(x => x.Estado == "Confirmada"),
            totalComprado = entradas.Where(x => x.Estado == "Confirmada").Sum(x => x.Total),
            entradasAnuladas = entradas.Count(x => x.Estado == "Anulada"),
            entradasBorrador = entradas.Count(x => x.Estado == "Borrador"),
            ultimaEntrada = entradas.Where(x => x.Estado == "Confirmada")
                                       .OrderByDescending(x => x.Fecha)
                                       .FirstOrDefault()?.Fecha
        };

        return Json(new { exito = true, entradas, resumen });
    }

}

