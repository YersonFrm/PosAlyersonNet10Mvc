using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Dominio.Request.Ventas;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Ventas.Ventas;

namespace PosAyG.Aplicacion.Servicios;

public class VentasApp : BaseValidationAplicacion, IVentasApp
{

    private readonly IVentasRepositorio _ventasRepositorio;
    private readonly ICajasRepositorio _cajasRepositorio;
    private readonly ISessionServicios _sessionServicios;
    private readonly ICotizacionesRepositorio _cotizacionesRepositorio;
    private readonly IProductosSucursalesRepositorio _productoSucursalRepositorio;
    private readonly IMapper _mapper;

    public VentasApp(IVentasRepositorio ventasRepositorio,
                     IMapper mapper,
                     ICajasRepositorio cajasRepositorio,
                     ISessionServicios sessionServicios,
                     ICotizacionesRepositorio cotizacionesRepositorio,
                     IProductosSucursalesRepositorio productoRepositorio)
    {
        _ventasRepositorio = ventasRepositorio;
        _mapper = mapper;
        _cajasRepositorio = cajasRepositorio;
        _sessionServicios = sessionServicios;
        _cotizacionesRepositorio = cotizacionesRepositorio;
        _productoSucursalRepositorio = productoRepositorio;
    }

    public async Task<DtResult<VentasQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null,
                                                               string? fechaDesde = null,
                                                               string? fechaHasta = null,
                                                               string? estado = null,
                                                               string? metodoPago = null,
                                                               Guid? sucursalId = null,
                                                               Guid? cajaId = null)
    {
        var query = _ventasRepositorio.GetQueryable(sucursalId);

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<VentasEstadoEnum>(estado, out var estadoEnum))
            query = query.Where(x => x.Estado == estadoEnum);

        if (!string.IsNullOrEmpty(metodoPago) && Enum.TryParse<VentasMetodoPagoEnum>(metodoPago, out var metodoEnum))
            query = query.Where(x => x.MetodoPago == metodoEnum);

        if (sucursalId.HasValue)
            query = query.Where(x => x.SucursalId == sucursalId.Value);

        if (cajaId.HasValue)
            query = query.Where(x => x.CajaId == cajaId.Value);

        return query.ProjectTo<VentasQuerys>(_mapper.ConfigurationProvider)
                    .AplicarFiltroGenerico(dtParameters);

    }

    public async Task<IEnumerable<VentasViewModel>> GetAllAsync(string? fechaDesde = null,
                                                                string? fechaHasta = null,
                                                                string? estado = null,
                                                                string? metodoPago = null,
                                                                Guid? sucursalId = null,
                                                                Guid? cajaId = null)
    {
        var query =  _ventasRepositorio.GetQueryable(sucursalId);

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<VentasEstadoEnum>(estado, out var estadoEnum))
            query = query.Where(x => x.Estado == estadoEnum);

        if (!string.IsNullOrEmpty(metodoPago) && Enum.TryParse<VentasMetodoPagoEnum>(metodoPago, out var metodoEnum))
            query = query.Where(x => x.MetodoPago == metodoEnum);

        if (sucursalId.HasValue)
            query = query.Where(x => x.SucursalId == sucursalId.Value);

        if (cajaId.HasValue)
            query = query.Where(x => x.CajaId == cajaId.Value);

        return await query.ProjectTo<VentasViewModel>(_mapper.ConfigurationProvider)
                          .ToListAsync();

    }

    public async Task<VentasViewModel> GetById(Guid Id)
    {
        var entidad = await _ventasRepositorio.GetByIdAsync(Id);
        return _mapper.Map<VentasViewModel>(entidad);
    }

    public async Task<ResumenVentasViewModel> GetResumenAsync(string? fechaDesde = null,
                                                             string? fechaHasta = null,
                                                             string? estado = null,
                                                             string? metodoPago = null,
                                                             Guid? sucursalId = null,
                                                             Guid? cajaId = null)
    {
        var query = _ventasRepositorio.GetQueryable(sucursalId);

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<VentasEstadoEnum>(estado, out var estadoEnum))
            query = query.Where(x => x.Estado == estadoEnum);

        if (!string.IsNullOrEmpty(metodoPago) && Enum.TryParse<VentasMetodoPagoEnum>(metodoPago, out var metodoEnum))
            query = query.Where(x => x.MetodoPago == metodoEnum);

        if (sucursalId.HasValue)
            query = query.Where(x => x.SucursalId == sucursalId.Value);

        if (cajaId.HasValue)
            query = query.Where(x => x.CajaId == cajaId.Value);


        return new ResumenVentasViewModel
        {
            TotalVentas = query.Where(x => x.Estado == VentasEstadoEnum.Completada).Sum(x => x.Total),
            CantidadVentas = query.Where(x => x.Estado == VentasEstadoEnum.Completada).Count(),
            TotalDescuentos = query.Where(x => x.Estado == VentasEstadoEnum.Completada).Sum(x => x.Descuento),
            VentasAnuladas = query.Where(x => x.Estado == VentasEstadoEnum.Anulada).Count()
        };
    }

    public async Task<VentasQuerys> GetByIdAsync(Guid Id)
    {
        var entidad = await _ventasRepositorio.GetByIdAsync(Id);
        var entidadMapper = _mapper.Map<VentasQuerys>(entidad);
        entidadMapper.DetalleVentas = _mapper.Map<ICollection<DetallesVentasQuerys>>(entidad?.DetalleVentas);
        return entidadMapper;
    }

    public async Task<IEnumerable<VentasViewModel>> GetVentasByClienteId(Guid Id)
        => await _ventasRepositorio.GetByIdFunc(x => x.ClienteId == Id)
                                    .ProjectTo<VentasViewModel>(_mapper.ConfigurationProvider)
                                    .ToListAsync();

    public async Task<IEnumerable<VentasViewModel>> GetVentasByCajaId(Guid Id)
        => await _ventasRepositorio.GetByIdFunc(x => x.CajaId == Id)
                                   .ProjectTo<VentasViewModel>(_mapper.ConfigurationProvider)
                                   .ToListAsync();

    public async Task<ValidationResult<ProcesarVentaResponse>> AddAsync(ProcesarVentaRequest request)
    {
        return await EjecutarAsync<ProcesarVentaResponse>(async (validacion) =>
        {
            if (request.Items == null || !request.Items.Any())
            {
                validacion.Errors.Add(
                new ValidationFailure("Carrito", "El carrito está vacío."));
                return;
            }

            if (request.Items.Any(i => i.Cantidad <= 0))
            {
                validacion.Errors.Add(
                new ValidationFailure("Carrito", "Hay productos con una cantidad inválida."));
                return;
            }

            if (!Enum.TryParse<VentasMetodoPagoEnum>(request.MetodoPago, true, out var metodo)
                || metodo == VentasMetodoPagoEnum.None
                || !Enum.IsDefined(metodo))
            {
                validacion.Errors.Add(
                new ValidationFailure("MetodoPago", "El método de pago no es válido."));
                return;
            }

            var caja = await _cajasRepositorio.GetByIdAsync(_sessionServicios.ObtenerCajaId());
            if (caja is null)
            {
                validacion.Errors.Add(
                new ValidationFailure("Caja", "Sin caja asignada"));
                return;
            }
            var sucursalId = _sessionServicios.ObtenerSucursalId();
            if (sucursalId == Guid.Empty)
            {
                validacion.Errors.Add(
                new ValidationFailure("Sucursal", "Este usuario no tiene una sucursal asignada"));
                return;
            }

            switch (caja.Estado)
            {
                case CajasEstadoEnum.Cerrada:
                    validacion.Errors.Add(
                        new ValidationFailure($"Caja {caja.Nombre}", "Esta caja está cerrada"));
                    return;
                case CajasEstadoEnum.Suspendida:
                    validacion.Errors.Add(
                        new ValidationFailure($"Caja {caja.Nombre}", "Esta caja está suspendida"));
                    return;
            }

            Cotizaciones? cotizacion = null;
            if (request.CotizacionId.HasValue && request.CotizacionId != Guid.Empty)
            {
                cotizacion = await _cotizacionesRepositorio.GetByIdAsync(request.CotizacionId.Value);

                if (cotizacion == null)
                {
                    validacion.Errors.Add(
                    new ValidationFailure("Cotizacion", "La cotización no existe."));
                    return;
                }

                if (cotizacion.Estado != CotizacionesEstadoEnum.Aceptada)
                {
                    validacion.Errors.Add(
                    new ValidationFailure($"Cotizacion {cotizacion.Folio}",
                                          $"Esta cotización no está en estado válido para convertir (estado actual: {cotizacion.Estado})."));
                }

                if (cotizacion.SucursalId != sucursalId)
                {
                    validacion.Errors.Add(
                    new ValidationFailure($"Cotizacion {cotizacion.Folio}",
                                           "Esta cotización pertenece a otra sucursal."));
                }

                if (!validacion.IsValid) return;
            }

            // ── Precios, descuentos, ITBIS y totales los calcula el servidor ─────────────
            // Del navegador solo se toma qué producto, cuánto y qué precio vio el cajero,
            // y este último únicamente para detectar que el carrito quedó desactualizado.
            var lineas = new List<LineaVentaCalculada>();
            var itemsServidor = new List<ItemCarritoRequest>();

            foreach (var grupo in request.Items.GroupBy(i => i.ProductoSucursalId))
            {
                var enviado = grupo.First();
                var ps = await _productoSucursalRepositorio.GetParaVentaAsync(grupo.Key);

                if (ps?.Producto == null || ps.SucursalId != sucursalId || !ps.Estado || !ps.Producto.Estado)
                {
                    validacion.Errors.Add(
                    new ValidationFailure($"Articulo {enviado.Nombre}",
                                           "Este artículo no está disponible en esta sucursal."));
                    continue;
                }

                var cantidad = grupo.Sum(i => i.Cantidad);

                // Chequeo amable; el definitivo es atómico dentro de la transacción del repositorio
                if (ps.StockActual < cantidad)
                {
                    validacion.Errors.Add(
                    new ValidationFailure("Articulo",
                                         $"Stock insuficiente para '{ps.Producto.Nombre}'. Disponible: {ps.StockActual}"));
                    continue;
                }

                var precioLista = ps.Producto.PrecioVenta;
                decimal? precioDescuento = null;

                var detalleCotizacion = cotizacion?.Detalles.FirstOrDefault(d => d.ProductoSucursalId == grupo.Key);
                if (detalleCotizacion != null)
                {
                    // Lo cotizado se respeta, sin descuentos adicionales
                    precioLista = detalleCotizacion.PrecioUnitario;
                }
                else
                {
                    precioDescuento = await _productoSucursalRepositorio.GetPrecioDescuentoVigenteAsync(grupo.Key);
                }

                var calculada = CalculadoraVenta.Linea(cantidad, precioLista, precioDescuento, ps.Producto.Itbis);

                if (Math.Abs(enviado.PrecioUnitario - calculada.PrecioUnitario) > 0.01m)
                {
                    validacion.Errors.Add(
                    new ValidationFailure($"Articulo {ps.Producto.Nombre}",
                                          $"El precio de '{ps.Producto.Nombre}' cambió: en el carrito {enviado.PrecioUnitario:N2}, " +
                                          $"vigente {calculada.PrecioUnitario:N2}. Vacía el carrito y vuelve a agregarlo."));
                    continue;
                }

                lineas.Add(calculada);
                itemsServidor.Add(new ItemCarritoRequest
                {
                    ProductoSucursalId = ps.Id,
                    ProductoId = ps.ProductoId,
                    Nombre = ps.Producto.Nombre,
                    Cantidad = cantidad,
                    PrecioUnitario = calculada.PrecioUnitario,
                    DescuentoLinea = calculada.DescuentoLinea,
                    Itbis = calculada.Itbis,
                    MontoItbis = calculada.MontoItbis,
                    Subtotal = calculada.Subtotal
                });
            }

            if (!validacion.IsValid) return;

            var descuentoGlobal = CalculadoraVenta.Redondear(request.DescuentoGlobal);
            var maximoDescuentoGlobal = lineas.Sum(l => l.Subtotal) - lineas.Sum(l => l.DescuentoLinea);
            if (descuentoGlobal < 0 || descuentoGlobal > maximoDescuentoGlobal)
            {
                validacion.Errors.Add(
                new ValidationFailure("DescuentoGlobal", "El descuento global no es válido."));
                return;
            }

            var totales = CalculadoraVenta.Totales(lineas, descuentoGlobal);

            if (totales.Total <= 0)
            {
                validacion.Errors.Add(
                new ValidationFailure("Total", "El total de la venta debe ser mayor que cero."));
                return;
            }

            if (Math.Abs(request.Total - totales.Total) > 0.01m)
            {
                validacion.Errors.Add(
                new ValidationFailure("Total",
                                      $"El total del carrito ({request.Total:N2}) no coincide con el total vigente ({totales.Total:N2}). Revisa el carrito."));
                return;
            }

            switch (metodo)
            {
                case VentasMetodoPagoEnum.Efectivo:
                    if (request.MontoEfectivo < totales.Total)
                        validacion.Errors.Add(
                        new ValidationFailure("MontoEfectivo", "El monto recibido es menor al total."));
                    request.MontoTarjeta = 0;
                    break;

                case VentasMetodoPagoEnum.Tarjeta:
                case VentasMetodoPagoEnum.TarjetaCredito:
                case VentasMetodoPagoEnum.TarjetaDebito:
                    request.MontoEfectivo = 0;
                    request.MontoTarjeta = totales.Total;
                    break;

                case VentasMetodoPagoEnum.Mixto:
                    if (request.MontoEfectivo < 0 || request.MontoTarjeta < 0
                        || request.MontoEfectivo + request.MontoTarjeta < totales.Total)
                        validacion.Errors.Add(
                        new ValidationFailure("MontoEfectivo", "Los montos del pago mixto no cubren el total."));
                    break;

                case VentasMetodoPagoEnum.Credito:
                    if (!request.ClienteId.HasValue || request.ClienteId == Guid.Empty)
                        validacion.Errors.Add(
                        new ValidationFailure("Cliente", "Una venta a crédito requiere un cliente."));
                    request.MontoEfectivo = 0;
                    request.MontoTarjeta = 0;
                    break;

                default: // Transferencia
                    request.MontoEfectivo = 0;
                    request.MontoTarjeta = 0;
                    break;
            }

            if (!validacion.IsValid) return;

            // Desde aquí el repositorio recibe solo valores calculados por el servidor
            request.Items = itemsServidor;
            request.Subtotal = totales.Subtotal;
            request.DescuentoGlobal = totales.DescuentoGlobal;
            request.Impuestos = totales.Impuestos;
            request.Total = totales.Total;
            request.MetodoPago = metodo.ToString();

            var resultado = await _ventasRepositorio.AddAsync(request, cotizacion);

            foreach (var error in resultado.Errors)
                validacion.Errors.Add(error);

            validacion.Data = resultado.Data;
        });
    }

    public async Task<ValidationResult> OpenAsync(Guid cajaId, decimal fondoApertura)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var caja = await _cajasRepositorio.GetByIdAsync(cajaId);

            if (caja == null)
            {
                validar.Errors.Add(new ValidationFailure("Caja", "La caja no existe."));
            }
            if (caja.Estado == CajasEstadoEnum.Abierta)
            {
                validar.Errors.Add(new ValidationFailure("Caja", "La caja ya esta abierta."));
            }
            if (caja.Estado == CajasEstadoEnum.Suspendida)
            {
                validar.Errors.Add(new ValidationFailure("Caja", "La caja suspendida"));
            }

            caja.Estado = CajasEstadoEnum.Abierta;
            caja.FondoApertura = fondoApertura;
            caja.Apertura = DateTime.Now;

            var resultado = await _ventasRepositorio.OpenAsync(caja);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult<CerrarCajaResponse>> CloseAsync(CerrarCajaRequest request) =>
        await _ventasRepositorio.CloseAsync(request);

    public async Task<ValidationResult> InactivateAsync(Guid id, string motivo)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _ventasRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new("Id", "Venta no encontrada."));
                return;
            }

            if (entidad.Estado == VentasEstadoEnum.Anulada)
            {
                validar.Errors.Add(new("Estado", "Esta venta ya fue anulada."));
                return;
            }

            if (entidad.DetalleVentas == null || entidad.DetalleVentas.Any() == false)
            {
                validar.Errors.Add(new("Ventas", "No existe detalles de ventas."));
                return;
            }

            if (validar.IsValid)
            {
                var resultado = await _ventasRepositorio.InactivateAsync(entidad, motivo);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }
        });
    }

       
}
