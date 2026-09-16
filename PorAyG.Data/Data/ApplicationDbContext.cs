using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PosAyG.Dominio.Entidades;

namespace PorAyG.Data.Data;

public class ApplicationDbContext : IdentityDbContext<Usuarios, Roles, Guid>
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Categorias> Categorias { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<Productos> Productos { get; set; }
    public DbSet<ProductoSucursales> ProductosxSucursales { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<DetallesVentas> DetalleVentas { get; set; }
    public DbSet<MovimientosInventarios> MovimientosInventario { get; set; }
    public DbSet<MovimientosCajas> MovimientosCajas { get; set; }
    public DbSet<CortesCajas> CortesCajas { get; set; }
    public DbSet<EntradasMercancias> EntradasMercancias { get; set; }
    public DbSet<DetalleEntradaMercancia> DetalleEntradaMercancia { get; set; }
    public DbSet<Sucursales> Sucursales { get; set; }
    public DbSet<Descuentos> Descuentos { get; set; }
    public DbSet<Alerta> Alertas { get; set; }
    public DbSet<Cotizaciones> Cotizaciones { get; set; }
    public DbSet<DetalleCotizaciones> DetalleCotizaciones { get; set; }
    public DbSet<Auditoria> Auditorias { get; set; }
    public bool IgnorarFiltroSucursal { get; set; } = false;
    public bool IgnorarAuditoria { get; set; } = false;

}
