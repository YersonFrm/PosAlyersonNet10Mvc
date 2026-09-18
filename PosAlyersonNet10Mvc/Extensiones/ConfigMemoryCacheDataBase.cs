using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using PosAlyersonNet10Mvc.Helpers;

namespace PosAlyersonNet10Mvc.Extensiones;

public static class ConfigMemoryCacheDataBase
{
    public static IServiceCollection AddMemoryCacheServer(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddMemoryCache();
        services.AddSingleton<ITicketStore, MemoryTicketStore>();

        // Configurar cookie para usar el ticket store
        services.AddOptions<CookieAuthenticationOptions>(
            IdentityConstants.ApplicationScheme)
            .Configure<ITicketStore>((options, store) =>
            {
                options.SessionStore = store;
            });

        return services;
    }
}

