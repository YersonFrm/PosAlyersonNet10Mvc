using Microsoft.Extensions.DependencyInjection;

namespace PosAyG.Share.Extensiones;

public static class ConfigAutoMapper
{
    public static IServiceCollection AddAutoMapper(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        services.AddAutoMapper(
             mapper =>
             {
                 mapper.AddProfile<ModelHaciaModelQuery>();
                 mapper.AddProfile<ViewModelHaciaModel>();
             }
        );

        return services;
    }
}
