using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Share.ViewsModels;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Clientes", orden: 1)]
public class ClientesController : BaseController
{
    private readonly IClienteApp _clientes;
    private readonly IProveedoresApp _proveedores;
    private readonly IVentasApp _ventas;
    public ClientesController(IClienteApp clientes,
                              IProveedoresApp proveedores,
                              IVentasApp ventas)
    {
        _clientes = clientes;
        _proveedores = proveedores;
        _ventas = ventas;
    }

    [HttpGet]
    public IActionResult Index()
        => View();


    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters)
        => Json(await _clientes.GetAllQueryAsync(dtParameters));


    [HttpGet]
    public async Task<IActionResult> Mantenimiento(Guid Id, string param)
    {
        ClientesViewModel? viewmodel = new()
        {
            Nombre = param
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _clientes.GetByIdAsync(Id);

            if (viewmodel is null)
            {
                return NotFound();
            }
        }

        return View(viewmodel);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(ClientesViewModel viewmodel)
    {
        if (!ModelState.IsValid) return CustomResponse(ModelState);

        var resultado = viewmodel.Id == Guid.Empty
            ? await _clientes.AddAsync(viewmodel)
            : await _clientes.UpdateAsync(viewmodel);

        return CustomResponse(resultado);
    }

    [HttpGet]
    public async Task<IActionResult> Historial(Guid id)
    {
        var cliente = await _clientes.GetByIdAsync(id);
        if (cliente is null) return NotFound();
        return Json(new { exito = true, data = cliente });
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerHistorialVentas(Guid clienteId)
    {
        var ventas = await _ventas.GetVentasByClienteId(clienteId);
        var cliente = await _clientes.GetByIdAsync(clienteId);

        var resumen = new
        {
            totalCompras = ventas.Count(x => x.Estado == PosAyG.Dominio.Enums.VentasEstadoEnum.Completada),
            totalGastado = ventas.Where(x => x.Estado == PosAyG.Dominio.Enums.VentasEstadoEnum.Completada).Sum(x => x.Total),
            totalDescuentos = ventas.Where(x => x.Estado == PosAyG.Dominio.Enums.VentasEstadoEnum.Completada).Sum(x => x.Descuento),
            ventasAnuladas = ventas.Count(x => x.Estado == PosAyG.Dominio.Enums.VentasEstadoEnum.Anulada),
            saldoDeuda = cliente?.SaldoDeuda ?? 0, // ← agregar
            ultimaCompra = ventas.Where(x => x.Estado == PosAyG.Dominio.Enums.VentasEstadoEnum.Completada)
                                    .OrderByDescending(x => x.Fecha)
                                    .FirstOrDefault()?.Fecha
        };

        return Json(new { exito = true, ventas, resumen });
    }


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _clientes.InactivateAsync(Id));
}

