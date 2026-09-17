using Microsoft.AspNetCore.Identity;
using PorAyG.Data.Data;
using PosAyG.Dominio.Entidades;

namespace PosAlyersonNet10Mvc.Extensiones;

public static class ConfigIdentityUser
{
    public static IServiceCollection AddIdentity(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddIdentity<Usuarios, Roles>(options => options.SignIn.RequireConfirmedAccount = false)
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddHttpContextAccessor();

        return services;
    }
}

