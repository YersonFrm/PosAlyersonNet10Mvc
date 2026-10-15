using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Request.Ventas;
using PosAyG.Share.Reportes.Ventas;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Inventario;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Ventas.Controllers;

[Authorize]
[ControllerDisplayName("Ventas", area: "Ventas", visible: false)]
public class VentasController : BaseController
{
    private readonly ICajasApp _cajas;
    private readonly ICategoriasApp _categorias;
    private readonly IProductosApp _productosServicios;
    private readonly IClienteApp _clientes;
    private readonly ISessionServicios _session;
    private readonly IVentasApp _ventas;
    private readonly IDescuentosApp _descuentos;
    private readonly ISucursalesApp _sucursalServicio;
    public VentasController(ICategoriasApp categorias,
                            IProductosApp productos,
                            IClienteApp clientes,
                            ISessionServicios session,
                            ICajasApp cajas,
                            IVentasApp ventas,
                            ISucursalesApp empresa,
                            IDescuentosApp descuentos)
    {
        _categorias = categorias;
        _productosServicios = productos;
        _clientes = clientes;
        _session = session;
        _cajas = cajas;
        _ventas = ventas;
        _sucursalServicio = empresa;
        _descuentos = descuentos;
    }


    [HttpGet]
    public IActionResult Index() => View(nameof(NuevaVenta));

    [HttpGet]
    public async Task<IActionResult> NuevaVenta()
    {
        var categoriasdb = await _categorias.GetAllActivoAsync();
        var categorias = categoriasdb
            .Where(x => x.PadreId != null)
            .Select(x => new CategoriasViewModel
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Icono = x.Icono
            });

        ViewBag.Categorias = categorias.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ProcesarVenta([FromBody] ProcesarVentaRequest request)
    {
        return CustomResponse(await _ventas.AddAsync(request));
    }

    // ─── CERRAR CAJA (endpoint para JS) ───────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarCaja([FromBody] CerrarCajaRequest request)
    {
        return CustomResponse(await _ventas.CloseAsync(request));
    }

    // ─── REGISTRAR MOVIMIENTO (endpoint para JS) ──────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarMovimiento([FromBody] RegistrarMovimientoRequest request)
    {
        return CustomResponse(await _cajas.AddAsync(request));
    }


    [HttpGet]
    public async Task<IActionResult> BuscarProductosVentas(string param, Guid? categoriaId = null)
    {
        if (string.IsNullOrWhiteSpace(param) && !categoriaId.HasValue) return Json(new List<object>());
        var productos = await _productosServicios.BuscarProductosVentasAsync(param, categoriaId);
        return Json(productos);
    }


    [HttpGet]
    public async Task<IActionResult> BuscarCliente(string param)
    {
        if (string.IsNullOrWhiteSpace(param))
            return CustomResponse(new List<ClientesViewModel>());

        var clientes = await _clientes.GetAllAsync();

        var resultado = clientes.Where(x => x.Nombre.ToLower().Contains(param.ToLower())
                     || x.RncCedula.Contains(param)
                     || x.Telefono.Contains(param))
            .Select(x => new ClientesViewModel
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Telefono = x.Telefono,
                RncCedula = x.RncCedula,
                LimiteCredito = x.LimiteCredito,
                SaldoDeuda = x.SaldoDeuda
            }).Take(5);

        return CustomResponse(resultado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AbrirCaja(AbrirCajaViewModel viewmodel)
    {
        return CustomResponse(await _ventas.OpenAsync(viewmodel.CajaId, viewmodel.FondoApertura));
    }


    [HttpGet]
    public async Task<IActionResult> VerificarEstadoCaja()
    {
        var cajaId = _session.ObtenerCajaId();

        if (cajaId == Guid.Empty)
            return CustomResponse(new { estado = "sin_caja" });

        var caja = await _cajas.GetByIdAsync(cajaId);

        if (caja == null)
            return CustomResponse(new { estado = "sin_caja" });

        return CustomResponse(new
        {
            estado = caja.Estado.ToString().ToLower(),
            cajaId = caja.Id,
            nombreCaja = caja.Nombre
        });
    }

    // ─── VISTA CIERRE DE CAJA ─────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> Cierre()
    {
        var cajaIdClaim = _session.ObtenerCajaId();

        if (cajaIdClaim == Guid.Empty)
            return NotFound("SinCaja");

        var caja = await _cajas.GetByIdAsync(cajaIdClaim);

        if (caja == null || caja.Estado != CajasEstadoEnum.Abierta)
            return RedirectToAction("Abrir");

        return View();
    }


    // ─── OBTENER RESUMEN (endpoint para JS) ───────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> ObtenerResumen(Guid? cajaId = null)
    {
        var cajaPropiaId = _session.ObtenerCajaId();
        var cajaObjetivoId = cajaId.HasValue && cajaId != Guid.Empty ? cajaId.Value : cajaPropiaId;
        var esAjena = cajaObjetivoId != cajaPropiaId;

        if (cajaObjetivoId == Guid.Empty)
            return CustomResponseError("No tienes caja asignada.");

        if (esAjena && !(_session.IsSuperAdmin || _session.TienePermisoEspecial("cerrar_caja_ajena")))
            return CustomResponseError("No tienes permiso para cerrar la caja de otro usuario.");

        var caja = await _cajas.GetByIdAsync(cajaObjetivoId);

        if (caja == null)
            return CustomResponseError("Caja no encontrada.");

        if (esAjena && !_session.IsSuperAdmin
            && !_session.ObtenerSucursalesDisponibles().Contains(caja.SucursalId))
            return CustomResponseError("No tienes acceso a la sucursal de esta caja.");

        if (caja.Estado != CajasEstadoEnum.Abierta)
            return CustomResponseError("La caja no está abierta.");

        // Obtener fecha del último corte de esta caja
        var CortesPorId = await _cajas.GetCortesCajasByCajaIdAsync(cajaPropiaId);
        var ultimoCorte = CortesPorId.Select(x => x.Fecha).FirstOrDefault();

        // Si nunca ha tenido corte, usar la apertura actual
        // Si ya tuvo cortes, usar la fecha del último corte como límite inferior
        DateTime desde = ultimoCorte == default
            ? caja.Apertura.Value
            : ultimoCorte;

        // Ventas del turno actual (desde la apertura)
        var ventas = await _ventas.GetVentasByCajaId(caja.Id);
        ventas = ventas.Where(x => x.Fecha >= desde && x.Estado == VentasEstadoEnum.Completada);

        // Movimientos de caja del turno
        var movimientos = await _cajas.GetAllMovimientosAsync(cajaId: caja.Id);
        movimientos = movimientos.Where(x => x.Fecha >= desde);

        // Totales por método de pago
        var totalEfectivo = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Efectivo).Sum(x => x.Total);

        var totalTarjeta = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Tarjeta).Sum(x => x.Total);

        var totalTransferencia = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Transferencia).Sum(x => x.Total);

        var totalCredito = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Credito).Sum(x => x.Total);

        var totalMixto = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Mixto).Sum(x => x.Total);

        var efectivoMixto = ventas.Where(x => x.MetodoPago == VentasMetodoPagoEnum.Mixto).Sum(x => x.MontoEfectivo);

        var totalEntradas = movimientos.Where(x => x.Tipo == MovimientoCajaTipoEnum.Entrada.ToString()).Sum(x => x.Monto);

        var totalSalidas = movimientos.Where(x => x.Tipo == MovimientoCajaTipoEnum.Salida.ToString()).Sum(x => x.Monto);

        // Efectivo esperado = fondo + ventas efectivo + parte efectivo del mixto + entradas - salidas
        var efectivoEsperado = caja.FondoApertura + totalEfectivo + efectivoMixto + totalEntradas - totalSalidas;

        var resumen = new ResumenCajaViewModel
        {
            CajaId = caja.Id,
            NombreCaja = caja.Nombre,
            Cajero = _session.NombreCompleto,
            Apertura = caja.Apertura != null ? caja.Apertura.Value : DateTime.Today,
            FondoApertura = caja.FondoApertura,
            TotalEfectivo = totalEfectivo + efectivoMixto,
            TotalTarjeta = totalTarjeta,
            TotalTransferencia = totalTransferencia,
            TotalCredito = totalCredito,
            TotalMixto = totalMixto,
            TotalEntradas = totalEntradas,
            TotalSalidas = totalSalidas,
            TotalVentas = ventas.Sum(x => x.Total),
            EfectivoEsperado = efectivoEsperado
        };

        return CustomResponse(resumen);
    }
   
    
    // ── Factura carta PDF ─────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> VerFacturaVenta(Guid id)
    {
        var venta = await _ventas.GetByIdAsync(id);
        if (venta == null) return NotFound();

        var empresa = await _sucursalServicio.GetByIdAsync();
        if (empresa == null) return NotFound();

        QuestPDF.Settings.License = LicenseType.Community;
        var pdf = new FacturaVenta(venta, empresa!).GeneratePdf();
        return File(pdf, "application/pdf");
    }

    [HttpGet]
    public async Task<IActionResult> DescargarFacturaVenta(Guid id)
    {
        var venta = await _ventas.GetByIdAsync(id);
        if (venta == null) return NotFound();

        var empresa = await _sucursalServicio.GetByIdAsync();
        if (empresa == null) return NotFound();

        QuestPDF.Settings.License = LicenseType.Community;
        var pdf = new FacturaVenta(venta, empresa!).GeneratePdf();
        return File(pdf, "application/pdf", $"Factura-{venta.Folio}.pdf");
    }

    // ── Ticket térmico ────────────────────────────────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> Ticket(Guid id)
    {
        var venta = await _ventas.GetByIdAsync(id);
        if (venta == null) return NotFound();

        var empresa = await _sucursalServicio.GetByIdAsync(venta.SucursalId);

        ViewBag.Empresa = empresa;

        return View(venta);
    }

}
