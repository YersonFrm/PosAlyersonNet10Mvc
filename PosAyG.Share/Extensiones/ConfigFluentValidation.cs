using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Request.Ventas;
using PosAyG.Share.Validaciones;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Cotizaciones;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;
using PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;
using PosAyG.Share.ViewsModels.Inventario;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PosAyG.Share.Extensiones;

public static class FluentValidationExtensions
{
    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        if (services == null) throw new ArgumentNullException(nameof(services));

        // Usa Display para mostrar el nombre del campo en los mensajes de error
        // en lugar del nombre de la propiedad
        ValidatorOptions.Global.DisplayNameResolver =
            (type, member, expression) => member?.GetCustomAttribute<DisplayAttribute>()?.GetName();

        services.AddScoped<IValidator<ClientesViewModel>, ClientesValidaciones>();
        services.AddScoped<IValidator<ProductosViewModel>, ProductosValidaciones>();
        services.AddScoped<IValidator<DescuentosViewModel>, DescuentosValidaciones>();
        services.AddScoped<IValidator<DescuentoMasivoViewModel>, DescuentosMasivosValidaciones>();
        services.AddScoped<IValidator<EntradaMercanciaViewModel>, EntradasMercanciaValidaciones>();
        services.AddScoped<IValidator<SucursalesViewModel>, SucursalesValidaciones>();
        services.AddScoped<IValidator<RolesViewModel>, RolesValidaciones>();

        services.AddScoped<IValidator<CajasViewModel>, CajasValidaciones>();
        services.AddScoped<IValidator<CerrarCajaRequest>, CerrarCajaValidation>();
        services.AddScoped<IValidator<ProveedoresViewModel>, ProveedoresValidaciones>();
        services.AddScoped<IValidator<CategoriasViewModel>, CategoriasValidaciones>();
        services.AddScoped<IValidator<ProductoSucursales>, ProductosSucursalesValidaciones>();
        services.AddScoped<IValidator<CotizacionesViewModel>, CotizacionesValidaciones>();
        services.AddScoped<IValidator<MiPerfilViewModel>, MiPerfilValidator>();

        services.AddScoped<IValidator<Usuarios>, UsuariosValidaciones>();
        services.AddScoped<IValidator<RegistrarMovimientoRequest>, MovimientosCajasValidaciones>();


        return services;
    }
}

