using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Helpers;
using PosAyG.Share.Servicios;

namespace PosAyG.Share.Extensiones;

public static class ConfigArchivos
{
    public static IServiceCollection AddArchivos(this IServiceCollection services, IConfiguration configuration)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));

        services.Configure<ArchivosConfig>(configuration.GetSection("ArchivosConfig"));
        services.AddScoped<IArchivoServicios, ArchivoServicios>();

        return services;
    }

}
