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

    public async Task<ValidationResult<ProcesarVentaResponse>> AddAsync(ProcesarVentaRequest request, Cotizaciones? cotizacion = null)
    {
        var response = new ProcesarVentaResponse();
        var stockBajo = new List<(string Nombre, int Stock, bool Agotado)>();

        var resultado = await EjecutarAsync(async (validacion) =>
        {
            // Una sola transacción para toda la venta: se guarda completa o no se guarda
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var cajaId = _sessionServicio.ObtenerCajaId();
            var sucursalId = _sessionServicio.ObtenerSucursalId();
            var usuarioId = _sessionServicio.ObtenerUserId();
            var metodo = Enum.Parse<VentasMetodoPagoEnum>(request.MetodoPago);   // la App ya lo validó

            // ── 1) Bloquear las filas que se van a tocar, siempre en el mismo orden ─────
            // Un UPDATE sin cambios toma el bloqueo hasta el commit: dos ventas del último producto
            // se serializan y la segunda ve el stock ya descontado (y se mantiene la auditoría,
            // porque las modificaciones siguen pasando por el ChangeTracker).
            var demanda = request.Items
                .GroupBy(i => i.ProductoSucursalId)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.Cantidad));

            foreach (var id in demanda.Keys.OrderBy(x => x))
            {
                await _context.ProductosxSucursales
                    .Where(x => x.Id == id)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.StockActual, x => x.StockActual));
            }

            var clienteId = request.ClienteId ?? Guid.Empty;
            if (metodo == VentasMetodoPagoEnum.Credito)
            {
                await _context.Clientes
                    .Where(c => c.Id == clienteId)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.SaldoDeuda, c => c.SaldoDeuda));
            }

            var cotizacionId = cotizacion?.Id ?? Guid.Empty;
            if (cotizacion != null)
            {
                await _context.Cotizaciones
                    .Where(c => c.Id == cotizacionId)
                    .ExecuteUpdateAsync(s => s.SetProperty(c => c.Estado, c => c.Estado));
            }

            // ── 2) Leer los datos ya bloqueados (frescos) y validar ─────────────────────
            var filas = new Dictionary<Guid, ProductoSucursales>();
            foreach (var (id, cantidad) in demanda)
            {
                var ps = await _context.ProductosxSucursales
                    .Include(x => x.Producto)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (ps == null)
                {
                    validacion.Errors.Add(
                    new ValidationFailure("Articulo", "Un artículo del carrito ya no existe en esta sucursal."));
                    continue;
                }

                await _context.Entry(ps).ReloadAsync();   // por si el contexto ya lo tenía en memoria

                if (ps.StockActual < cantidad)
                    validacion.Errors.Add(
                    new ValidationFailure("Articulo",
                                         $"Stock insuficiente para '{ps.Producto?.Nombre}'. Disponible: {ps.StockActual}"));

                filas[id] = ps;
            }

            Clientes? cliente = null;
            if (metodo == VentasMetodoPagoEnum.Credito)
            {
                cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Id == clienteId);

                if (cliente == null)
                {
                    validacion.Errors.Add(
                    new ValidationFailure("Cliente", "El cliente no existe."));
                }
                else
                {
                    await _context.Entry(cliente).ReloadAsync();

                    if (cliente.SaldoDeuda + request.Total > cliente.LimiteCredito)
                        validacion.Errors.Add(
                        new ValidationFailure("Credito",
                                             $"El total excede el crédito disponible del cliente ({cliente.LimiteCredito - cliente.SaldoDeuda:N2})."));
                }
            }

            if (cotizacion != null)
            {
                await _context.Entry(cotizacion).ReloadAsync();

                if (cotizacion.Estado != CotizacionesEstadoEnum.Aceptada)
                    validacion.Errors.Add(
                    new ValidationFailure($"Cotizacion {cotizacion.Folio}",
                                          "Esta cotización ya fue convertida o dejó de estar aceptada."));
            }

            if (!validacion.IsValid)
            {
                await transaction.RollbackAsync();
                return;
            }

            // ── 3) Aplicar todo ─────────────────────────────────────────────────────────
            var folio = $"V-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

            var venta = new Venta
            {
                Id = Guid.NewGuid(),
                Folio = folio,
                CajeroId = usuarioId,
                ClienteId = request.ClienteId,
                SucursalId = sucursalId,
                CajaId = cajaId,
                SubTotal = request.Subtotal,
                Descuento = request.DescuentoGlobal + request.Items.Sum(d => d.DescuentoLinea),
                Impuesto = request.Impuestos,
                Total = request.Total,
                MontoEfectivo = request.MontoEfectivo,
                MontoTarjeta = request.MontoTarjeta,
                MetodoPago = metodo,
                Estado = VentasEstadoEnum.Completada,
                Fecha = DateTime.Now,
            };

            _context.Ventas.Add(venta);

            foreach (var item in request.Items)
            {
                var ps = filas[item.ProductoSucursalId];

                _context.DetalleVentas.Add(new DetallesVentas
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    ProductoId = ps.ProductoId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario,
                    DescuentoLinea = item.DescuentoLinea,
                    Itbis = item.Itbis,
                    MontoItbis = item.MontoItbis,
                    SubTotal = item.Subtotal
                });

                ps.StockActual -= item.Cantidad;

                _context.MovimientosInventario.Add(new MovimientosInventarios
                {
                    Id = Guid.NewGuid(),
                    ProductoId = ps.ProductoId,
                    SucursalId = sucursalId,
                    Tipo = MovimientosInventarioEnum.Salida,
                    Cantidad = item.Cantidad,
                    Motivo = $"Venta {folio}",
                    UsuarioId = usuarioId,
                    Fecha = DateTime.Now
                });
            }

            foreach (var ps in filas.Values)
                if (ps.StockActual <= ps.StockMinimo)
                    stockBajo.Add((ps.Producto?.Nombre ?? "Producto", ps.StockActual, ps.StockActual == 0));

            // Una sola vez por venta (antes se sumaba una vez por cada ítem)
            if (cliente != null)
                cliente.SaldoDeuda += request.Total;

            if (cotizacion != null)
            {
                cotizacion.Estado = CotizacionesEstadoEnum.Convertida;
                cotizacion.VentaId = venta.Id;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // ── 4) Con la venta ya confirmada: avisos de stock bajo (no deben tumbarla) ──
            foreach (var (nombre, stock, agotado) in stockBajo)
            {
                try
                {
                    await _alertasRepositorio.AddAlerta
                    (
                        AlertaTipoEnum.StockBajo,
                        $"Stock bajo: '{nombre}' tiene {stock} unidades.",
                        icono: "ti ti-alert-triangle",
                        color: agotado ? "danger" : "warning",
                        url: "/Productos/Index"
                    );
                }
                catch
                {
                    // la venta ya quedó guardada; una alerta fallida no la invalida
                }
            }

            response.Id = venta.Id;
            response.Exito = true;
            response.Mensaje = "Venta procesada correctamente.";
            response.Folio = folio;
            response.Cambio = metodo == VentasMetodoPagoEnum.Efectivo
                ? Math.Max(0, request.MontoEfectivo - request.Total)
                : 0;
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

    //public async Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request)
    //{
    //    var response = new ValidationResult<CerrarCajaResponse>();
    //    var newCorte = new CortesCajas();

    //    var resultado = await EjecutarAsync(async (validacion) =>
    //    {
    //        var cajaIdClaim = _sessionServicio.ObtenerCajaId();
    //        if (cajaIdClaim == Guid.Empty)
    //        {
    //            validacion.Errors.Add(
    //            new ValidationFailure("Caja", "No tienes caja asignada."));
    //            return;
    //        }

    //        var caja = await _context.Cajas.FindAsync(cajaIdClaim);
    //        if (caja == null)
    //        {
    //            validacion.Errors.Add(
    //            new ValidationFailure("Caja", "No encontrada."));
    //            return;
    //        }
    //        if (caja.Estado != CajasEstadoEnum.Abierta)
    //        {
    //            validacion.Errors.Add(
    //            new ValidationFailure("Caja", "No esta abierta."));
    //            return;
    //        }

    //        var ultimoCorte = await _context.CortesCajas
    //            .Where(x => x.CajaId == caja.Id)
    //            .OrderByDescending(x => x.Fecha)
    //            .Select(x => x.Fecha)
    //            .FirstOrDefaultAsync();

    //        DateTime desde = ultimoCorte == default
    //                       ? caja.Apertura.Value
    //                       : ultimoCorte;

    //        // Recalcular efectivo esperado
    //        var ventas = await _context.Ventas
    //                .Where(x => x.CajaId == caja.Id
    //                         && x.Fecha >= desde
    //                         && x.Estado == VentasEstadoEnum.Completada
    //                         && x.MetodoPago == VentasMetodoPagoEnum.Efectivo)
    //                .SumAsync(x => x.Total);

    //        var entradas = await _context.MovimientosCajas
    //           .Where(x => x.CajaId == caja.Id
    //                    && x.Fecha >= desde
    //                    && x.Tipo == MovimientoCajaTipoEnum.Entrada)
    //           .SumAsync(x => x.Monto);

    //        var salidas = await _context.MovimientosCajas
    //            .Where(x => x.CajaId == caja.Id
    //                     && x.Fecha >= desde
    //                     && x.Tipo == MovimientoCajaTipoEnum.Salida)
    //            .SumAsync(x => x.Monto);

    //        var efectivoEsperado = caja.FondoApertura + ventas + entradas - salidas;
    //        var diferencia = request.EfectivoContado - efectivoEsperado;

    //        var usuarioId = _sessionServicio.ObtenerUserId();

    //        using var transaction = await _context.Database.BeginTransactionAsync();

    //        newCorte.Id = Guid.NewGuid();
    //        newCorte.CajaId = caja.Id;
    //        newCorte.UsuarioId = usuarioId;
    //        newCorte.FondoApertura = caja.FondoApertura;
    //        newCorte.TotalVentas = ventas;
    //        newCorte.TotalEntradas = entradas;
    //        newCorte.TotalSalidas = salidas;
    //        newCorte.EfectivoEsperado = efectivoEsperado;
    //        newCorte.EfectivoContado = request.EfectivoContado;
    //        newCorte.Diferencia = diferencia;
    //        newCorte.Fecha = DateTime.Now;
    //        newCorte.Observaciones = request.Observaciones;

    //        _context.CortesCajas.Add(newCorte);

    //        // Cerrar la caja
    //        caja.Estado = CajasEstadoEnum.Cerrada;
    //        caja.Cierre = DateTime.UtcNow;

    //        if (validacion.IsValid)
    //        {
    //            await _context.SaveChangesAsync();
    //            await transaction.CommitAsync();
    //        }
    //        else
    //        {
    //            await transaction.RollbackAsync();
    //            validacion.Errors.Add(
    //            new ValidationFailure("Caja", "Error al cerrar la caja"));
    //        }
    //    });

    //    return new ValidationResult<CerrarCajaResponse>
    //    {
    //        Data = new CerrarCajaResponse
    //        {
    //            Exito = true,
    //            Mensaje = "Caja cerrada correctamente.",
    //            EfectivoEsperado = newCorte.EfectivoEsperado,
    //            EfectivoContado = request.EfectivoContado,
    //            Diferencia = newCorte.Diferencia
    //        },
    //        Errors = resultado.Errors
    //    };
    //}
    
    public async Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request)
    {
        var newCorte = new CortesCajas();
        var resultado = await EjecutarAsync(async (validacion) =>
        {
            // ── Caja objetivo: la propia o una ajena ─────────────────────────────
            var cajaPropiaId = _sessionServicio.ObtenerCajaId();
            var cajaObjetivoId = request.CajaId.HasValue && request.CajaId != Guid.Empty
                ? request.CajaId.Value
                : cajaPropiaId;
            var esAjena = cajaObjetivoId != cajaPropiaId;

            if (cajaObjetivoId == Guid.Empty)
            {
                validacion.Errors.Add(new ValidationFailure("Caja", "No tienes caja asignada."));
                return;
            }

            if (esAjena && !(_sessionServicio.IsSuperAdmin
                          || _sessionServicio.TienePermisoEspecial("cerrar_caja_ajena")))
            {
                validacion.Errors.Add(new ValidationFailure("Caja",
                    "No tienes permiso para cerrar la caja de otro usuario."));
                return;
            }

            var caja = await _context.Cajas.FindAsync(cajaObjetivoId);
            if (caja == null)
            {
                validacion.Errors.Add(new ValidationFailure("Caja", "No encontrada."));
                return;
            }

            // ← Se revalida aquí: este POST es independiente del GET del resumen
            if (esAjena && !_sessionServicio.IsSuperAdmin
                && !_sessionServicio.ObtenerSucursalesIdAsignadas().Contains(caja.SucursalId))
            {
                validacion.Errors.Add(new ValidationFailure("Caja",
                    "No tienes acceso a la sucursal de esta caja."));
                return;
            }

            if (esAjena && string.IsNullOrWhiteSpace(request.MotivoCierre))
            {
                validacion.Errors.Add(new ValidationFailure("MotivoCierre",
                    "El motivo es obligatorio al cerrar la caja de otro usuario."));
                return;
            }

            if (caja.Estado != CajasEstadoEnum.Abierta)
            {
                validacion.Errors.Add(new ValidationFailure("Caja", "No esta abierta."));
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

            // ── Recalcular efectivo esperado ─────────────────────────────────────
            var ventasEfectivo = await _context.Ventas
                .Where(x => x.CajaId == caja.Id
                         && x.Fecha >= desde
                         && x.Estado == VentasEstadoEnum.Completada
                         && x.MetodoPago == VentasMetodoPagoEnum.Efectivo)
                .SumAsync(x => x.Total);

            // ← NUEVO: parte en efectivo de las ventas mixtas (igual que ObtenerResumen)
            var efectivoMixto = await _context.Ventas
                .Where(x => x.CajaId == caja.Id
                         && x.Fecha >= desde
                         && x.Estado == VentasEstadoEnum.Completada
                         && x.MetodoPago == VentasMetodoPagoEnum.Mixto)
                .SumAsync(x => x.MontoEfectivo);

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

            var totalEfectivoVentas = ventasEfectivo + efectivoMixto;
            var efectivoEsperado = caja.FondoApertura + totalEfectivoVentas + entradas - salidas;
            var diferencia = request.EfectivoContado - efectivoEsperado;

            var usuarioId = _sessionServicio.ObtenerUserId();

            using var transaction = await _context.Database.BeginTransactionAsync();

            newCorte.Id = Guid.NewGuid();
            newCorte.CajaId = caja.Id;
            // ← En un cierre ajeno el corte pertenece al dueño de la caja, no a quien cierra
            newCorte.UsuarioId = esAjena ? (caja.UsuarioId ?? usuarioId) : usuarioId;
            newCorte.FondoApertura = caja.FondoApertura;
            newCorte.TotalVentas = totalEfectivoVentas;
            newCorte.TotalEntradas = entradas;
            newCorte.TotalSalidas = salidas;
            newCorte.EfectivoEsperado = efectivoEsperado;
            newCorte.EfectivoContado = request.EfectivoContado;
            newCorte.Diferencia = diferencia;
            newCorte.Fecha = DateTime.Now;
            newCorte.Observaciones = request.Observaciones;

            // ← NUEVO: rastro de quién cerró y por qué
            newCorte.CerradoPorUsuarioId = esAjena ? usuarioId : null;
            newCorte.MotivoCierreAjeno = esAjena ? request.MotivoCierre : null;

            _context.CortesCajas.Add(newCorte);

            caja.Estado = CajasEstadoEnum.Cerrada;
            caja.Cierre = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        });

        var exito = resultado.IsValid;

        // ← Data siempre viene poblada: si el JS lee data.exito, no revienta con null
        return new ValidationResult<CerrarCajaResponse>
        {
            Data = new CerrarCajaResponse
            {
                Exito = exito,
                Mensaje = exito
                    ? "Caja cerrada correctamente."
                    : string.Join("\n", resultado.Errors.Select(e => e.ErrorMessage)),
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
