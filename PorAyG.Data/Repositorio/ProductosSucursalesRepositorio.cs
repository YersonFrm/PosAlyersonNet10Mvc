using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class ProductosSucursalesRepositorio : BaseValidationRepositorio, IProductosSucursalesRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public ProductosSucursalesRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public IQueryable<ProductoSucursales> GetQueryable(Guid? sucursalId = null) =>
            _context.ProductosxSucursales
                    .Include(p => p.Producto)
                    .Include(p => p.Sucursal)
                    .Include(p => p.Producto!.Categoria)
                    .Include(p => p.Producto!.Proveedor)
                    .AsSplitQuery()
                    .FiltrarPorSucursalesAsignadas(_sessionServicios, sucursalId, x => x.SucursalId);

    // Sin seguimiento a propósito: la venta vuelve a leer el stock ya bloqueado dentro de su transacción
    public async Task<ProductoSucursales?> GetParaVentaAsync(Guid id) =>
        await _context.ProductosxSucursales
              .AsNoTracking()
              .Include(p => p.Producto)
              .FirstOrDefaultAsync(x => x.Id == id);

    // Se consulta la tabla por la FK real (ProductoSucursalId). La colección ProductoSucursales.Descuentos
    // NO sirve: DescuentosMapping usa WithMany() sin inversa y EF le crea una FK sombra siempre nula.
    public async Task<decimal?> GetPrecioDescuentoVigenteAsync(Guid productoSucursalId)
    {
        var ahora = DateTime.Now;
        return await _context.Descuentos
              .AsNoTracking()
              .Where(d => d.ProductoSucursalId == productoSucursalId && d.Estado && d.FechaExpiracion > ahora)
              .OrderBy(d => d.PrecioConDescuento)
              .Select(d => (decimal?)d.PrecioConDescuento)
              .FirstOrDefaultAsync();
    }

    public async Task<ProductoSucursales?> GetByIdAsync(Guid id) =>
        await _context.ProductosxSucursales
              .Include(p => p.Producto)
              .Include(p => p.Sucursal)
              .Include(p => p.Producto!.Categoria)
              .Include(p => p.Producto!.Proveedor)
              .AsSplitQuery()
              .FirstOrDefaultAsync(x => x.Id == id);


    public async Task<ValidationResult<Guid>> AddAsync(Productos entidad)
    {
        return await EjecutarAsync<Guid>(async (validacion) =>
        {
            if (await _context.Productos.AnyAsync(x => x.Nombre == entidad.Nombre))
            {
                validacion.Errors.Add(new ValidationFailure("Productos", "El nombre del producto ya existe."));
            }

            if (validacion.IsValid)
            {
                await _context.Productos.AddAsync(entidad);
                await _context.SaveChangesAsync();

                validacion.Data = entidad.Id;
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Productos entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Productos.AnyAsync(x => x.Nombre == entidad.Nombre && x.Id != entidad.Id))
            {
                validacion.Errors.Add(new ValidationFailure("Productos", "El nombre del producto ya existe."));
            }

            if (validacion.IsValid)
            {
                _context.Productos.Update(entidad);

                if (entidad.ProductoSucursales?.Any() == true)
                {
                    foreach (var s in entidad.ProductoSucursales)
                    {
                        if (s.Id != Guid.Empty)
                        {
                            var ps = await _context.ProductosxSucursales.FindAsync(s.Id);

                            if (ps != null)
                            {
                                ps.StockActual = s.StockActual;
                                ps.StockMinimo = s.StockMinimo;
                                ps.Estado = s.Estado;
                            }
                        }
                        else
                        {
                            var existe = await _context.ProductosxSucursales.AnyAsync(x =>
                                x.ProductoId == entidad.Id &&
                                x.SucursalId == s.SucursalId);

                            if (!existe)
                            {
                                await _context.ProductosxSucursales.AddAsync(new ProductoSucursales
                                {
                                    Id = Guid.NewGuid(),
                                    ProductoId = entidad.Id,
                                    SucursalId = s.SucursalId,
                                    StockActual = s.StockActual,
                                    StockMinimo = s.StockMinimo,
                                    Estado = s.Estado
                                });

                                entidad.ProductoSucursales.Remove(s);
                            }
                        }
                    }

                }
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(ProductoSucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = false;
            _context.ProductosxSucursales.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(ProductoSucursales entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.ProductosxSucursales.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }
}
