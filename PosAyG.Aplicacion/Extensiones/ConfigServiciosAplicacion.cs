using Microsoft.Extensions.DependencyInjection;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Aplicacion.Servicios;
using PosAyG.Dominio.Interfaz;

namespace PosAyG.Aplicacion.Extensiones;

public static class ConfigServiciosAplicacion
{
    public static IServiceCollection AddServiciosAplicacion(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        // Servicios de Alertas
        services.AddScoped<IClienteApp, ClientesApp>();
        services.AddScoped<IProveedoresApp, ProveedoresApp>();
        services.AddScoped<ICajasApp, CajasApp>();
        services.AddScoped<IProductosApp, ProductosApp>();
        services.AddScoped<IDescuentosApp, DescuentosApp>();
        services.AddScoped<IEntradaMercanciasApp, EntradaMercanciasApp>();
        services.AddScoped<IRolApp, RolApp>();
        services.AddScoped<IUsuariosApp, UsuariosApp>();
        services.AddScoped<ISucursalesApp, SucursalesApp>();
        services.AddScoped<IAuditoriasApp, AuditoriasApp>();
        
        services.AddScoped<IAlertasApp, AlertasApp>();
        services.AddScoped<IProductoSucursalesApp, ProductoSucursalesApp>();
        services.AddScoped<ICategoriasApp, CategoriasApp>();
        services.AddScoped<ICotizacionesApp, CotizacionesApp>();
        services.AddScoped<IVentasApp, VentasApp>();
       

        return services;
    }
}
