using Microsoft.Extensions.DependencyInjection;
using PorAyG.Data.Repositorio;
using PorAyG.Dominio.Interfaz;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Extensiones;

public static class ConfigServiciosEntidades
{
    public static IServiceCollection AddServiciosEntidades(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        // Servicios de Entidades
        services.AddScoped<ICategoriaRepositorio, CategoriaRepositorio>();
        services.AddScoped<IClienteRepositorio, ClienteRepositorio>();
        services.AddScoped<IDescuentosRepositorio, DescuentosRepositorio>();
        services.AddScoped<IEntadaMercanciasRepositorio, EntradaMercanciasRepositorio>();
        services.AddScoped<IProductosRepositorio, ProductosRespoitorio>();
        services.AddScoped<IProductoImagenesRepositorio, ProductosImagenesRepositorio>();
        services.AddScoped<IProveedorRepositorio, ProveedorRepositorio>();
        services.AddScoped<IMovimientosCajasRepositorio,  MovimientosCajasRepositorio>();
        services.AddScoped<ICajasRepositorio, CajasRepositorio>();
        services.AddScoped<ISucursalesRepositorio, SucursalesRepositorio>();
        services.AddScoped<IUsuarioRepositorio, UsuarioRepositorio>();
        services.AddScoped<IRolRepositorio, RolRepositorio>();
        services.AddScoped<IAuditoriaRepositorio, AuditoriaRepositorio>();

        services.AddScoped<IProductosSucursalesRepositorio, ProductosSucursalesRepositorio>();
        services.AddScoped<IProveedorRepositorio, ProveedorRepositorio>();
        services.AddScoped<IAlertasRepositorio, AlertasRepositorio>();
        services.AddScoped<ICotizacionesRepositorio, CotizacionesRepositorio>();
        services.AddScoped<IVentasRepositorio, VentasRepositorio>();
        services.AddScoped<ICajasCoretesRepositorio, CajasCoretesRepositorio>();

        return services;
    }
}
