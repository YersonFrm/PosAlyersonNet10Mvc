using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class CotizacionesRepositorio : BaseValidationRepositorio, ICotizacionesRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public CotizacionesRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public IQueryable<Cotizaciones> GetQueryable(Guid? sucursalId = null) =>
        _context.Cotizaciones
        .Include(x => x.Sucursal)
        .Include(x => x.Cliente)
        .Include(x => x.Vendedor)
        .Include(x => x.Venta)
        .AsSplitQuery()
        .FiltrarPorSucursalesAsignadas(_sessionServicios, sucursalId, x => x.SucursalId)
        .AsQueryable();

    public async Task<Cotizaciones?> GetByIdAsync(Guid id) =>
        await _context.Cotizaciones
             .Include(x => x.Detalles)
             .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ValidationResult> AddAsync(Cotizaciones entidad) =>
         await EjecutarAsync(async (validacion) =>
         {
             if (validacion.IsValid)
             {
                 await _context.Cotizaciones.AddAsync(entidad);
                 await _context.SaveChangesAsync();
             }
         });

    public async Task<ValidationResult<Guid>> ConvertirATransaccionAsync(Cotizaciones cotizacion,
                                                                                 Guid usuarioId,
                                                                                 Guid cajaId) =>
        await EjecutarAsync<Guid>(async (validacion) =>
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            var folioVenta = $"V-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

            var venta = new Venta
            {
                Id = Guid.NewGuid(),
                Folio = folioVenta,
                CajeroId = usuarioId,
                ClienteId = cotizacion.ClienteId,
                SucursalId = cotizacion.SucursalId,
                CajaId = cajaId,
                SubTotal = cotizacion.SubTotal,
                Descuento = cotizacion.Descuento,
                Impuesto = cotizacion.Impuesto,
                Total = cotizacion.Total,
                MetodoPago = VentasMetodoPagoEnum.Efectivo,
                Estado = VentasEstadoEnum.Completada,
                Fecha = DateTime.Now
            };

            await _context.Ventas.AddAsync(venta);

            foreach (var det in cotizacion.Detalles)
            {
                var ps = await _context.ProductosxSucursales
                    .Include(x => x.Producto)
                    .FirstOrDefaultAsync(x => x.Id == det.ProductoSucursalId);

                if (ps == null)
                {
                    validacion.Errors.Add(new ValidationFailure("Producto",
                        $"El producto '{det.NombreProducto}' ya no está disponible en esta sucursal."));
                    await transaction.RollbackAsync();
                    return;
                }

                if (ps.StockActual < det.Cantidad)
                {
                    validacion.Errors.Add(new ValidationFailure("Stock",
                        $"Stock insuficiente para '{det.NombreProducto}'. Disponible: {ps.StockActual}"));
                    await transaction.RollbackAsync();
                    return;
                }

                await _context.DetalleVentas.AddAsync(new DetallesVentas
                {
                    Id = Guid.NewGuid(),
                    VentaId = venta.Id,
                    ProductoId = ps.ProductoId,
                    Cantidad = det.Cantidad,
                    PrecioUnitario = det.PrecioUnitario,
                    DescuentoLinea = det.DescuentoLinea,
                    Itbis = det.Itbis,
                    MontoItbis = det.MontoItbis,
                    SubTotal = det.SubTotal
                });
                ps.StockActual -= det.Cantidad;
            }

            cotizacion.Estado = CotizacionesEstadoEnum.Convertida;
            cotizacion.VentaId = venta.Id;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            validacion.Data = venta.Id;
        });


    public async Task<ValidationResult> UpdateAsync(Cotizaciones entidad) =>
        await EjecutarAsync(async (validacion) =>
        {
            if (validacion.IsValid)
            {
                _context.Cotizaciones.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });

    public async Task<ValidationResult> InactivateAsync(Cotizaciones entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = CotizacionesEstadoEnum.Cancelada;
            _context.Cotizaciones.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Cotizaciones entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Cotizaciones.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
