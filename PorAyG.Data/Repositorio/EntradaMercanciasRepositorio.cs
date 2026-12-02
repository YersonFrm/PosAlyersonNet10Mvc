using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class EntradaMercanciasRepositorio : BaseValidationRepositorio, IEntadaMercanciasRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public EntradaMercanciasRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public IQueryable<EntradasMercancias> GetQueryable()
    => _context.EntradasMercancias
               .Include(x => x.Proveedor)
               .Include(x => x.Usuario)
               .Include(x => x.Sucursal)
               .AsSplitQuery()
               .AsQueryable();

    public async Task<EntradasMercancias?> GetByIdAsync(Guid id)
        => await _context.EntradasMercancias
                .Include(x => x.Proveedor)
                .Include(x => x.Usuario)
                .Include(x => x.Sucursal)
                .Include(x => x.Detalles)
                .Include(x => x.Detalles).ThenInclude(x => x.Producto)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ValidationResult> AddAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.EntradasMercancias.AnyAsync(x =>
                x.NumeroFactura == entidad.NumeroFactura &&
                x.ProveedorId == entidad.ProveedorId))
            {
                validacion.Errors.Add(new ValidationFailure($"No. factura: {entidad.NumeroFactura}",
                    "Ya existe una entrada con ese número de factura para este proveedor."));
            }

            entidad.Total = entidad.Detalles.Sum(x => x.Subtotal);

            if (validacion.IsValid)
            {
                await _context.EntradasMercancias.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var entrada = await _context.EntradasMercancias
                .Include(x => x.Detalles)
                .FirstOrDefaultAsync(x => x.Id == entidad.Id);

            if (entrada == null)
            {
                validacion.Errors.Add(new ValidationFailure("Id", "Entrada no encontrada."));
                return;
            }

            if (entrada.Estado != EntradaMercanciaEstadoEnum.Borrador)
            {
                validacion.Errors.Add(new ValidationFailure("Estado",
                    "Solo se pueden editar entradas en estado Borrador."));
                return;
            }

            // Solo se copian los campos editables: Estado, UsuarioId, etc. no se toman del formulario
            entrada.ProveedorId = entidad.ProveedorId;
            entrada.SucursalId = entidad.SucursalId;   // quítalo si la sucursal no debe cambiar al editar
            entrada.NumeroFactura = entidad.NumeroFactura;
            entrada.Fecha = entidad.Fecha;
            entrada.Observaciones = entidad.Observaciones;

            // Reemplazar el detalle
            _context.DetalleEntradaMercancia.RemoveRange(entrada.Detalles.ToList());

            var nuevos = entidad.Detalles.Select(d => new DetalleEntradaMercancia
            {
                Id = Guid.NewGuid(),
                EntradaId = entrada.Id,
                ProductoId = d.ProductoId,
                Cantidad = d.Cantidad,
                CostoUnitario = d.CostoUnitario,
                Subtotal = d.Cantidad * d.CostoUnitario   // se calcula en el servidor
            }).ToList();

            await _context.DetalleEntradaMercancia.AddRangeAsync(nuevos);
            entrada.Total = nuevos.Sum(x => x.Subtotal);

            await _context.SaveChangesAsync();   // una sola vez: todo o nada
        });
    }
    public async Task<ValidationResult> InactivateAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            // Solo una entrada confirmada ya sumó stock; si queda negativo se cancela todo
            if (entidad.Estado == EntradaMercanciaEstadoEnum.Confirmada)
            {
                await RevertirStockAsync(entidad, validacion);
                if (!validacion.IsValid) return;
            }

            entidad.Estado = EntradaMercanciaEstadoEnum.Anulada;
            _context.EntradasMercancias.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.EntradasMercancias.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }

    //public async Task<ValidationResult> ConfirmarAsync(EntradasMercancias entidad)
    //{
    //    return await EjecutarAsync(async (validacion) =>
    //    {

    //        foreach (var detalle in entidad.Detalles)
    //        {
    //            var producto = await _context.ProductosxSucursales
    //                                         .Include(x => x.Producto)
    //                                         .FirstOrDefaultAsync(x => x.ProductoId == detalle.ProductoId &&
    //                                                              x.SucursalId == entidad.SucursalId);

    //            if (producto == null || producto.Producto == null) continue;
    //            producto.StockActual += (int)detalle.Cantidad;
    //            producto.Producto.PrecioCompra = detalle.CostoUnitario;
    //        }

    //        _context.EntradasMercancias.Update(entidad);
    //        await _context.SaveChangesAsync();
    //    });
    //}

    public async Task<ValidationResult> ConfirmarAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var filas = new List<(ProductoSucursales Fila, DetalleEntradaMercancia Detalle)>();

            foreach (var detalle in entidad.Detalles)
            {
                if (detalle.Cantidad % 1 != 0)
                {
                    validacion.Errors.Add(new ValidationFailure("Detalles",
                        "El inventario se maneja en unidades enteras: revisa las cantidades."));
                    continue;
                }

                var fila = await _context.ProductosxSucursales
                    .Include(x => x.Producto)
                    .FirstOrDefaultAsync(x => x.ProductoId == detalle.ProductoId &&
                                              x.SucursalId == entidad.SucursalId);

                if (fila == null || fila.Producto == null)
                {
                    validacion.Errors.Add(new ValidationFailure("Detalles",
                        "Hay productos que no están asignados a la sucursal de la entrada."));
                    continue;
                }

                filas.Add((fila, detalle));
            }

            if (validacion.Errors.Any()) return;   // no se aplica nada

            foreach (var (fila, detalle) in filas)
            {
                fila.StockActual += (int)detalle.Cantidad;
                fila.Producto!.PrecioCompra = detalle.CostoUnitario;
            }

            _context.EntradasMercancias.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> ReabrirAsync(EntradasMercancias entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            await RevertirStockAsync(entidad, validacion);
            if (!validacion.IsValid) return;   // no se toca nada

            _context.EntradasMercancias.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    /// <summary>
    /// Resta del stock lo que la entrada sumó al confirmarse. Valida todo primero:
    /// si algún producto quedaría con stock negativo (o no existe en la sucursal),
    /// agrega errores y NO modifica nada.
    /// </summary>
    private async Task RevertirStockAsync(EntradasMercancias entidad, ValidationResult validacion)
    {
        // Si un producto aparece en varias líneas se suma antes de comparar contra el stock
        var porProducto = entidad.Detalles
            .GroupBy(d => d.ProductoId)
            .Select(g => new { ProductoId = g.Key, Cantidad = g.Sum(x => x.Cantidad) })
            .ToList();

        var cambios = new List<(ProductoSucursales Fila, int Cantidad)>();

        foreach (var item in porProducto)
        {
            if (item.Cantidad % 1 != 0)
            {
                validacion.Errors.Add(new ValidationFailure("Detalles",
                    "El inventario se maneja en unidades enteras: revisa las cantidades."));
                continue;
            }

            var fila = await _context.ProductosxSucursales
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(x => x.ProductoId == item.ProductoId &&
                                          x.SucursalId == entidad.SucursalId);

            if (fila == null)
            {
                validacion.Errors.Add(new ValidationFailure("Detalles",
                    "Hay productos que no están asignados a la sucursal de la entrada."));
                continue;
            }

            var cantidad = (int)item.Cantidad;
            var resultante = fila.StockActual - cantidad;

            if (resultante < 0)
            {
                validacion.Errors.Add(new ValidationFailure("Stock",
                    $"No se puede continuar: «{fila.Producto?.Nombre}» quedaría con stock negativo " +
                    $"({resultante}). Stock actual: {fila.StockActual}, a descontar: {cantidad}."));
                continue;
            }

            cambios.Add((fila, cantidad));
        }

        if (!validacion.IsValid) return;   // nada se aplica si hay algún error

        foreach (var (fila, cantidad) in cambios)
            fila.StockActual -= cantidad;
    }

}
