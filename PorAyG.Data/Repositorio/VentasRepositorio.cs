using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PorAyG.Dominio.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Request.Ventas;
using System.Linq.Expressions;

namespace PorAyG.Data.Repositorio;

public class VentasRepositorio : BaseValidationRepositorio, IVentasRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicio;
    private readonly IAlertasRepositorio _alertasRepositorio;

    public VentasRepositorio(ApplicationDbContext context,
                             ISessionServicios sessionServicio,
                             IAlertasRepositorio alertasRepositorio)
    {
        _context = context;
        _sessionServicio = sessionServicio;
        _alertasRepositorio = alertasRepositorio;
    }

    public IQueryable<Venta> GetQueryable(Guid? sucursalId = null) =>
        _context.Ventas
                .Include(x => x.DetalleVentas)
                .Include(x => x.Cliente)
                .Include(x => x.Caja)
                .Include(x => x.Cajero)
                .Include(x => x.Sucursal)
                .AsSplitQuery()
                .FiltrarPorSucursalesAsignadas(_sessionServicio, sucursalId, x => x.SucursalId)
                .AsQueryable();

    public IQueryable<Venta> GetByIdFunc(Expression<Func<Venta, bool>> predicate) =>
        _context.Ventas
                .Include(x => x.DetalleVentas)
                .Include(x => x.Cliente)
                .Include(x => x.Caja)
                .Include(x => x.Cajero)
                .Include(x => x.Sucursal)
                .AsSplitQuery()
                .Where(predicate)
                .AsQueryable();

    public async Task<Venta?> GetByIdAsync(Guid id) =>
        await _context.Ventas
                      .Include(x => x.DetalleVentas)
                            .ThenInclude(x => x.Producto)
                      .Include(x => x.Cliente)
                      .Include(x => x.Caja)
                      .Include(x => x.Cajero)
                      .Include(x => x.Sucursal)
                      .AsSplitQuery()
                      .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ValidationResult<ProcesarVentaResponse>> AddAsync(ProcesarVentaRequest request, Cotizaciones? cotizaciones = null)
    {
        var response = new ProcesarVentaResponse();

        var resultado = await EjecutarAsync(async (validacion) =>
        {           
            using var transaction = await _context.Database.BeginTransactionAsync();

            var cajaId = _sessionServicio.ObtenerCajaId();
            var sucursalId = _sessionServicio.ObtenerSucursalId();

            var folio = $"V-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

            var venta = new Venta
            {
                Id = Guid.NewGuid(),
                Folio = folio,
                CajeroId = _sessionServicio.ObtenerUserId(),
                ClienteId = request.ClienteId,
                SucursalId = sucursalId,
                CajaId = cajaId,
                SubTotal = request.Subtotal,
                Descuento = request.DescuentoGlobal + request.Items.Sum(d => d.DescuentoLinea),
                Impuesto = request.Impuestos,
                Total = request.Total,
                MontoEfectivo = request.MontoEfectivo,
                MontoTarjeta = request.MontoTarjeta,
                MetodoPago = Enum.Parse<VentasMetodoPagoEnum>(request.MetodoPago),
                Estado = VentasEstadoEnum.Completada,
                Fecha = DateTime.Now,
            };

            _context.Ventas.Add(venta);

            foreach (var item in request.Items)
            {
                // ← Obtener ProductoSucursal
                var ps = await _context.ProductosxSucursales
                    .Include(x => x.Producto)
                    .FirstOrDefaultAsync(x => x.Id == item.ProductoSucursalId);

                _context.DetalleVentas.Add(new DetallesVentas
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    ProductoId = ps!.ProductoId, // ← ID del producto
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario,
                    DescuentoLinea = item.DescuentoLinea,
                    Itbis = item.Itbis,
                    MontoItbis = item.MontoItbis,
                    SubTotal = item.Subtotal
                });

                // ← Descontar stock de ProductoSucursales
                ps.StockActual -= item.Cantidad;

                _context.MovimientosInventario.Add(new MovimientosInventarios
                {
                    Id = Guid.NewGuid(),
                    ProductoId = ps.ProductoId,
                    SucursalId = sucursalId,
                    Tipo = MovimientosInventarioEnum.Salida,
                    Cantidad = item.Cantidad,
                    Motivo = $"Venta {folio}",
                    UsuarioId = _sessionServicio.ObtenerUserId(),
                    Fecha = DateTime.Now
                });

                // ← Alerta stock bajo usando ProductoSucursales
                if (ps.StockActual <= ps.StockMinimo)
                    await _alertasRepositorio.AddAlerta
                    (
                        AlertaTipoEnum.StockBajo,
                        $"Stock bajo: '{ps.Producto.Nombre}' tiene {ps.StockActual} unidades.",
                        icono: "ti ti-alert-triangle",
                        color: ps.StockActual == 0 ? "danger" : "warning",
                        url: "/Productos/Index"
                    );

                // ← Ya validado arriba, aquí solo se aplica
                if (cotizaciones != null)
                {
                    cotizaciones.Estado = CotizacionesEstadoEnum.Convertida;
                    cotizaciones.VentaId = venta.Id;
                }

                if (request.MetodoPago == "Credito" && request.ClienteId.HasValue)
                {
                    var cliente = await _context.Clientes.FindAsync(request.ClienteId.Value);
                    if (cliente != null)
                        cliente.SaldoDeuda += request.Total;
                }

                if (validacion.IsValid)
                {
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    response.Id = venta.Id;
                    response.Exito = true;
                    response.Mensaje = "Venta procesada correctamente.";
                    response.Folio = folio;
                    response.Cambio = request.MetodoPago == "Efectivo"
                        ? request.MontoEfectivo - request.Total
                        : 0;
                }
                else
                {
                    await transaction.RollbackAsync();
                    validacion.Errors.Add(
                    new ValidationFailure("Venta", "Error al procesar la venta."));
                }
            }
        });

        return new ValidationResult<ProcesarVentaResponse>
        {
            Data = response,
            Errors = resultado.Errors
        };
    }

    public async Task<ValidationResult> OpenAsync(Caja caja)
    {
        return await EjecutarAsync(async (validar) =>
        {
            _context.Cajas.Update(caja);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request)
    {
        var response = new ValidationResult<CerrarCajaResponse>();
        var newCorte = new CortesCajas();

        var resultado = await EjecutarAsync(async (validacion) =>
        {
            var cajaIdClaim = _sessionServicio.ObtenerCajaId();
            if (cajaIdClaim == Guid.Empty)
            {
                validacion.Errors.Add(
                new ValidationFailure("Caja", "No tienes caja asignada."));
                return;
            }

            var caja = await _context.Cajas.FindAsync(cajaIdClaim);
            if (caja == null)
            {
                validacion.Errors.Add(
                new ValidationFailure("Caja", "No encontrada."));
                return;
            }
            if (caja.Estado != CajasEstadoEnum.Abierta)
            {
                validacion.Errors.Add(
                new ValidationFailure("Caja", "No esta abierta."));
                return;
            }

            var ultimoCorte = await _context.CortesCajas
                .Where(x => x.CajaId == caja.Id)
                .OrderByDescending(x => x.Fecha)
                .Select(x => x.Fecha)
                .FirstOrDefaultAsync();

            DateTime desde = ultimoCorte == default
                           ? caja.Apertura.Value
                           : ultimoCorte;

            // Recalcular efectivo esperado
            var ventas = await _context.Ventas
                    .Where(x => x.CajaId == caja.Id
                             && x.Fecha >= desde
                             && x.Estado == VentasEstadoEnum.Completada
                             && x.MetodoPago == VentasMetodoPagoEnum.Efectivo)
                    .SumAsync(x => x.Total);

            var entradas = await _context.MovimientosCajas
               .Where(x => x.CajaId == caja.Id
                        && x.Fecha >= desde
                        && x.Tipo == MovimientoCajaTipoEnum.Entrada)
               .SumAsync(x => x.Monto);

            var salidas = await _context.MovimientosCajas
                .Where(x => x.CajaId == caja.Id
                         && x.Fecha >= desde
                         && x.Tipo == MovimientoCajaTipoEnum.Salida)
                .SumAsync(x => x.Monto);

            var efectivoEsperado = caja.FondoApertura + ventas + entradas - salidas;
            var diferencia = request.EfectivoContado - efectivoEsperado;

            var usuarioId = _sessionServicio.ObtenerUserId();

            using var transaction = await _context.Database.BeginTransactionAsync();

            newCorte.Id = Guid.NewGuid();
            newCorte.CajaId = caja.Id;
            newCorte.UsuarioId = usuarioId;
            newCorte.FondoApertura = caja.FondoApertura;
            newCorte.TotalVentas = ventas;
            newCorte.TotalEntradas = entradas;
            newCorte.TotalSalidas = salidas;
            newCorte.EfectivoEsperado = efectivoEsperado;
            newCorte.EfectivoContado = request.EfectivoContado;
            newCorte.Diferencia = diferencia;
            newCorte.Fecha = DateTime.Now;
            newCorte.Observaciones = request.Observaciones;

            _context.CortesCajas.Add(newCorte);

            // Cerrar la caja
            caja.Estado = CajasEstadoEnum.Cerrada;
            caja.Cierre = DateTime.UtcNow;

            if (validacion.IsValid)
            {
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            else
            {
                await transaction.RollbackAsync();
                validacion.Errors.Add(
                new ValidationFailure("Caja", "Error al cerrar la caja"));
            }
        });

        return new ValidationResult<CerrarCajaResponse>
        {
            Data = new CerrarCajaResponse
            {
                Exito = true,
                Mensaje = "Caja cerrada correctamente.",
                EfectivoEsperado = newCorte.EfectivoEsperado,
                EfectivoContado = request.EfectivoContado,
                Diferencia = newCorte.Diferencia
            },
            Errors = resultado.Errors
        };
    }

    public async Task<ValidationResult> InactivateAsync(Venta entidad, string motivo)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var resultado = await EjecutarAsync(async (validacion) =>
        {
            // Revertir stock
            foreach (var detalle in entidad.DetalleVentas!)
            {
                //var producto = await _context.Productos.FindAsync(detalle.ProductoId);
                //if (producto == null) continue;
                //producto.StockActual += detalle.Cantidad;

                // Movimiento de inventario
                await _context.MovimientosInventario.AddAsync(new MovimientosInventarios
                {
                    Id = Guid.NewGuid(),
                    ProductoId = detalle.ProductoId,
                    Tipo = MovimientosInventarioEnum.Entrada,
                    Cantidad = detalle.Cantidad,
                    Motivo = $"Anulación venta {entidad.Folio}",
                    UsuarioId = _sessionServicio.ObtenerUserId(),
                    Fecha = DateTime.UtcNow
                });

                // Revertir saldo de crédito si aplica
                if (entidad.MetodoPago == VentasMetodoPagoEnum.Credito && entidad.ClienteId.HasValue)
                {
                    var cliente = await _context.Clientes.FindAsync(entidad.ClienteId.Value);
                    if (cliente != null)
                        cliente.SaldoDeuda -= entidad.Total;
                }

                // Anular venta
                entidad.Estado = VentasEstadoEnum.Anulada;
                entidad.Motivo = motivo;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                await _alertasRepositorio.AddAlerta(
                    AlertaTipoEnum.General,
                    $"Venta {entidad.Folio} fue anulada. Motivo: {motivo}",
                    icono: "ti ti-ban",
                    color: "danger",
                    url: "/Ventas/HistorialVentas/Index"
                );
            }
            
        });

        if (!resultado.IsValid)
        {
            await transaction.RollbackAsync();
            resultado.Errors.Add(new ValidationFailure("Venta", "Error al anular la venta."));            
        }

        return resultado;
    }

    public async Task<ValidationResult> DeleteAsync(Venta entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Ventas.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
