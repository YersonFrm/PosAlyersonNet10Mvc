using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PorAyG.Data.Data;

namespace PorAyG.Data.Extensiones;

public static class ConfigDatabase
{
    public static IServiceCollection AddDatabase(this IServiceCollection services,
                                                 IConfiguration configuration)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'Conexion Local/Web' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySQL(connectionString, mysqlBuilder =>
            {
                mysqlBuilder.UseParameterizedCollectionMode(ParameterTranslationMode.Constant);
            }));

        services.AddDatabaseDeveloperPageExceptionFilter();

        return services;
    }
}
