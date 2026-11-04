using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Configuration;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.EntityConfiguration.Admin;
using PosAyG.Dominio.EntityConfiguration.Global;
using PosAyG.Dominio.EntityConfiguration.Ventas;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Data;

public class ApplicationDbContext : IdentityDbContext<Usuarios, Roles, Guid>
{
    private readonly ISessionServicios? _session;
    private readonly IHttpContextAccessor? _httpContextAccessor;
    private readonly string? _connectionString;
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
                                ISessionServicios? session = null,
                                IHttpContextAccessor? httpContextAccessor = null,
                                IConfiguration? configuration = null)
        : base(options)
    {
        _session = session;
        _httpContextAccessor = httpContextAccessor;
        _connectionString = configuration?.GetConnectionString("ConexionLocal");
    }

    public DbSet<Caja> Cajas { get; set; }
    public DbSet<Categorias> Categorias { get; set; }
    public DbSet<Proveedores> Proveedores { get; set; }
    public DbSet<Productos> Productos { get; set; }
    public DbSet<ProductoSucursales> ProductosxSucursales { get; set; }
    public DbSet<ProductoImagenes> ProductoImagenes { get; set; }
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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new RolesMapping());
        modelBuilder.ApplyConfiguration(new RolesClaimsMapping());
        modelBuilder.ApplyConfiguration(new UsuarioMapping());
        modelBuilder.ApplyConfiguration(new CajasMapping());
        modelBuilder.ApplyConfiguration(new CategoriasMapping());
        modelBuilder.ApplyConfiguration(new ProveedoresMapping());
        modelBuilder.ApplyConfiguration(new ProductosMapping());
        modelBuilder.ApplyConfiguration(new ClientesMapping());
        modelBuilder.ApplyConfiguration(new VentasMapping());
        modelBuilder.ApplyConfiguration(new DetalleVentasMapping());
        modelBuilder.ApplyConfiguration(new MovimientosInventarioMapping());
        modelBuilder.ApplyConfiguration(new MovimientosCajasMapping());
        modelBuilder.ApplyConfiguration(new EntradasMercanciaMapping());
        modelBuilder.ApplyConfiguration(new DetalleEntradaMercanciaMapping());
        modelBuilder.ApplyConfiguration(new ConfiguracionSucursalesMapping());
        modelBuilder.ApplyConfiguration(new DescuentosMapping());
        modelBuilder.ApplyConfiguration(new AlertaMapping());
        modelBuilder.ApplyConfiguration(new ProductoSucursalesMapping());
        modelBuilder.ApplyConfiguration(new CotizacionesMapping());
        modelBuilder.ApplyConfiguration(new DetalleCotizacionesMapping());
        modelBuilder.ApplyConfiguration(new AuditoriaMapping());
        modelBuilder.ApplyConfiguration(new ProductoImagenesMapping());
        modelBuilder.ApplyConfiguration(new AlertaMapping());

        // ← Agregar super admin
        //modelBuilder.CrearSuperAdmin();

        base.OnModelCreating(modelBuilder);

        // ← Aplicar mappings
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ← Global Query Filter para sucursal
        modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(ITieneSucursal).IsAssignableFrom(t.ClrType))
            .ToList()
            .ForEach(t =>
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(AplicarFiltroSucursal),
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(t.ClrType);

                method.Invoke(this, new object[] { modelBuilder });
            });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // ══════════════════════════════════════════════════════════════════
        // 1. Inyectar SucursalId en entidades nuevas ANTES de capturar auditoría
        //    (así el snapshot de auditoría ya incluye la sucursal correcta)
        // ══════════════════════════════════════════════════════════════════
        if (_session != null)
        {
            await ValidarSucursalDeCambiosAsync(cancellationToken);
        }

        // ══════════════════════════════════════════════════════════════════
        // 2. Capturar snapshot de auditoría (ya con SucursalId correcto)
        // ══════════════════════════════════════════════════════════════════
        var registrosAuditoria = IgnorarAuditoria
            ? new List<Auditoria>()
            : CapturarCambiosParaAuditoria();

        // ══════════════════════════════════════════════════════════════════
        // 3. Guardar los cambios principales
        // ══════════════════════════════════════════════════════════════════
        var resultado = await base.SaveChangesAsync(cancellationToken);

        // ══════════════════════════════════════════════════════════════════
        // 4. Persistir auditoría en contexto aislado, solo si el guardado principal fue exitoso
        // ══════════════════════════════════════════════════════════════════
        if (registrosAuditoria.Any() && !string.IsNullOrEmpty(_connectionString))
        {
            try
            {
                // ← Crear el contexto MANUALMENTE, sin pasar por el DI container
                var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
                optionsBuilder.UseMySQL(_connectionString, mysqlBuilder =>
                {
                    mysqlBuilder.UseParameterizedCollectionMode(ParameterTranslationMode.Constant);
                });

                // ← Instancia "desnuda", sin session/httpContextAccessor (no los necesita)
                await using var contextoAuditoria = new ApplicationDbContext(optionsBuilder.Options);
                contextoAuditoria.IgnorarAuditoria = true;
                contextoAuditoria.Auditorias.AddRange(registrosAuditoria);
                await contextoAuditoria.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                // ← nunca tumbar la operación principal
            }
        }

        return resultado;
    }

    private List<Auditoria> CapturarCambiosParaAuditoria()
    {
        var registros = new List<Auditoria>();

        if (_session == null) return registros;

        var usuarioId = _session.ObtenerUserId();
        var nombreUsuario = _session.NombreCompleto ?? "Sistema";
        var ip = _httpContextAccessor?.HttpContext?.Connection?.RemoteIpAddress?.ToString();

        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is not Auditoria
                     && (e.State == EntityState.Added ||
                         e.State == EntityState.Modified ||
                         e.State == EntityState.Deleted))
            .ToList();

        foreach (var entry in entries)
        {
            var nombreEntidad = entry.Entity.GetType().Name;

            string? valoresAntes = null;
            string? valoresDespues = null;

            if (entry.State == EntityState.Added)
            {
                valoresDespues = SerializarPropiedades(entry.CurrentValues);
            }
            else if (entry.State == EntityState.Modified)
            {
                valoresAntes = SerializarPropiedades(entry.OriginalValues);
                valoresDespues = SerializarPropiedades(entry.CurrentValues);
            }
            else if (entry.State == EntityState.Deleted)
            {
                valoresAntes = SerializarPropiedades(entry.OriginalValues);
            }

            var propId = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id");
            var entidadId = propId?.CurrentValue?.ToString();

            registros.Add(new Auditoria
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                NombreUsuario = nombreUsuario,
                Accion = entry.State switch
                {
                    EntityState.Added => "Crear",
                    EntityState.Modified => "Editar",
                    EntityState.Deleted => "Eliminar",
                    _ => "Desconocido"
                },
                Entidad = nombreEntidad,
                EntidadId = entidadId,
                ValoresAntes = valoresAntes,
                ValoresDespues = valoresDespues,
                Fecha = DateTime.Now,
                IpAddress = ip
            });
        }

        return registros;
    }

    private string SerializarPropiedades(PropertyValues valores)
    {
        var dict = new Dictionary<string, object?>();
        foreach (var prop in valores.Properties)
            dict[prop.Name] = valores[prop];

        return System.Text.Json.JsonSerializer.Serialize(dict);
    }

    private void AplicarFiltroSucursal<T>(ModelBuilder builder) where T : class, ITieneSucursal
    {
        builder.Entity<T>().HasQueryFilter(e =>
               IgnorarFiltroSucursal ||
               _session == null ||
               _session.IsSuperAdmin ||
               (_session.ObtenerSucursalesIdAsignadas().Count > 1 && _session.PuedeGestionarSucursales) ||
               e.SucursalId == _session.ObtenerSucursalId());
    }

    private async Task ValidarSucursalDeCambiosAsync(CancellationToken ct)
    {
        var entradas = ChangeTracker.Entries()
            .Where(e => e.Entity is ITieneSucursal &&
                        (e.State == EntityState.Modified || e.State == EntityState.Deleted))
            .ToList();

        foreach (var entry in entradas)
        {
            var entidad = (ITieneSucursal)entry.Entity;
            var esBorrado = entry.State == EntityState.Deleted;
            var propiedad = entry.Property(nameof(ITieneSucursal.SucursalId));

            var sucursalBd = entidad.SucursalId;

            // El valor en memoria NO es confiable cuando:
            //  · se borra (stub o ViewModel mapeado)
            //  · SucursalId está marcada como modificada (Update(model))
            //  · está vacío (stub con Attach + IsModified en otra propiedad)
            if (esBorrado || propiedad.IsModified || entidad.SucursalId == Guid.Empty)
            {
                var leida = await LeerSucursalDeBdAsync(entry, ct);

                // Falla cerrado, y con el mismo mensaje exista o no el registro:
                // no revela si pertenece a otra sucursal.
                if (leida == null)
                    throw new InvalidOperationException("El registro no existe o no tienes acceso a él.");

                sucursalBd = leida.Value;
            }

            // 1) El registro debe vivir hoy en una sucursal a la que el usuario accede
            if (!_session!.PuedeAccederASucursal(sucursalBd))
                throw new InvalidOperationException("No tienes acceso a este registro.");

            // 2) Si la edición MUEVE el registro, el destino también debe ser accesible.
            //    Solo aplica si SucursalId se va a escribir: en un stub no entra en el UPDATE.
            if (!esBorrado && propiedad.IsModified
                && sucursalBd != entidad.SucursalId
                && !_session.PuedeAccederASucursal(entidad.SucursalId))
                throw new InvalidOperationException("No tienes acceso a la sucursal indicada.");
        }
    }
      
    private async Task<Guid?> LeerSucursalDeBdAsync(EntityEntry entry, CancellationToken ct)
    {
        // Por si GetDatabaseValuesAsync respeta el filtro global: SuperAdmin o quien gestiona
        // varias debe poder leer registros de sus otras sucursales.
        var previo = IgnorarFiltroSucursal;
        IgnorarFiltroSucursal = true;
        try
        {
            var bd = await entry.GetDatabaseValuesAsync(ct);
            return bd?.GetValue<Guid>(nameof(ITieneSucursal.SucursalId));
        }
        finally
        {
            IgnorarFiltroSucursal = previo;
        }
    }

}
