using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace PosAlyersonNet10Mvc.Middleware;

public class AutenticacionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ITempDataDictionaryFactory _tempDataFactory;

    // Rutas exactas
    private static readonly string[] _rutasExactas =
    [
        "/",
        "/Home/Index"
    ];

    // Rutas por prefijo
    private static readonly string[] _rutasPrefijos =
    [
        "/Usuarios/Index",
        "/Usuarios/Mantenimiento",
        "/Usuarios/Todos",
        "/Usuarios/EditarUsuario",
        "/Sucursales/TodasParaFiltro",

        "/Usuarios/login",
        "/Usuarios/CerrarSession",
        "/Usuarios/MiPerfil",
        
        //"/Ventas/Ventas",
        

        "/Home/SinSucursal",
        "/Home/Error",
        "/Home/SeleccionarSucursal"
    ];
    public AutenticacionMiddleware(RequestDelegate next, ITempDataDictionaryFactory tempDataFactory)
    {
        _next = next;
        _tempDataFactory = tempDataFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var tempData = _tempDataFactory.GetTempData(context);
        var ruta = context.Request.Path.Value ?? string.Empty;

        // 1. Raíz
        if (ruta == "/")
        {
            var resultadoAuth = await context.AuthenticateAsync();
            if (!resultadoAuth.Succeeded)
            {
                context.Response.Redirect("/Usuarios/Login");
                return;
            }
            await _next(context);
            return;
        }

        // 2. Rutas excluidas y estáticos
        bool esExcluida = _rutasExactas.Any(r =>
                      ruta.Equals(r, StringComparison.OrdinalIgnoreCase))
                          ||
                          _rutasPrefijos.Any(r =>
                              ruta.StartsWith(r, StringComparison.OrdinalIgnoreCase));

        bool esEstatico = ruta.StartsWith("/css", StringComparison.OrdinalIgnoreCase) ||
                          ruta.StartsWith("/js", StringComparison.OrdinalIgnoreCase) ||
                          ruta.StartsWith("/lib", StringComparison.OrdinalIgnoreCase) ||
                          ruta.StartsWith("/images", StringComparison.OrdinalIgnoreCase) ||
                          ruta.StartsWith("/fonts", StringComparison.OrdinalIgnoreCase) ||
                          ruta.StartsWith("/hubs", StringComparison.OrdinalIgnoreCase) ||
                          Path.HasExtension(ruta);

        if (esExcluida || esEstatico)
        {
            await _next(context);
            return;
        }

        var resultado = await context.AuthenticateAsync();
        var autenticado = resultado.Succeeded &&
                          resultado.Principal?.Identity?.IsAuthenticated == true;

        var usuario = resultado.Principal;
        var esSuperAdmin = usuario!.HasClaim(c => c.Type == "superadministrador" && c.Value == "super_admin_control_total");

        // ← Leer "IsVendedor" desde Session (no Claims)
        var isVendedorJson = context.Session.GetString("IsVendedor");
        var esVendedor = !string.IsNullOrEmpty(isVendedorJson) &&
                         System.Text.Json.JsonSerializer.Deserialize<bool>(isVendedorJson);
        // 3. Verificar autenticación
        if (!autenticado)
        {
            bool esAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                          context.Request.ContentType?.Contains("application/json") == true;

            if (esAjax)
            {
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                var htmlBody = $@"
                <div class='text-center py-2'>
                    <div style='font-size:2.5rem; line-height:1;'>🔒</div>
                    <h5 class='fw-bold mt-2 mb-1'>Sesión Expirada</h5>
                    <p class='text-muted mb-0'>Por favor inicia sesión nuevamente para continuar.</p>
                </div>";

                await context.Response.WriteAsync(
                    System.Text.Json.JsonSerializer.Serialize(new
                    {
                        exito = false,
                        codigo = 401,
                        mensaje = "Sesión expirada. Por favor inicia sesión nuevamente.",
                        htmlBody = htmlBody
                    })
                );
                return;
            }

            tempData["ErrorMensaje"] = "Sesión expirada. Por favor inicia sesión nuevamente.";
            tempData["ErrorTipo"] = "Session Expirada";
            tempData["ErrorStatusCode"] = 401;

            ((TempDataDictionary)tempData).Save();

            context.Response.Redirect("/Home/Error");
            return;
        }

        var controlador = context.GetRouteValue("controller")?.ToString()?.ToLower();

        // 4. Verificar sucursal ← AHORA sí, ya sabemos que está autenticado
        var sucursalId = resultado.Principal!.FindFirst("SucursalId")?.Value;
        if (string.IsNullOrEmpty(sucursalId) || sucursalId == Guid.Empty.ToString())
        {
            var rutasSinSucursal = new[]
            {
                "/Home",
                "/Alertas",
                "/Admin"
            };

            bool necesitaSucursal = !rutasSinSucursal.Any(r =>
                ruta.StartsWith(r, StringComparison.OrdinalIgnoreCase));

            if (necesitaSucursal)
            {
                bool esAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                              context.Request.ContentType?.Contains("application/json") == true;

                if (esAjax)
                {
                    context.Response.StatusCode = 403;
                    context.Response.ContentType = "application/json";
                    var htmlBody = $@"
                    <div class='text-center py-2'>
                        <div style='font-size:2.5rem; line-height:1;'>🏢</div>
                        <h5 class='fw-bold mt-2 mb-1'>Sin Sucursal Asignada</h5>
                        <p class='text-muted mb-0'>No tienes una sucursal asignada. Contacta al administrador.</p>
                    </div>";
                    await context.Response.WriteAsync(
                        System.Text.Json.JsonSerializer.Serialize(new
                        {
                            exito = false,
                            codigo = 403,
                            mensaje = "No tienes una sucursal asignada.",
                            htmlBody = htmlBody
                        })
                    );
                    return;
                }

                tempData["ErrorMensaje"] = "No tienes una sucursal asignada. Contacta al administrador.";
                tempData["ErrorTipo"] = "Sin sucursal";
                tempData["ErrorStatusCode"] = 403;

                ((TempDataDictionary)tempData).Save();

                context.Response.Redirect("/Home/Error");
                return;
            }
        }

        if (!esSuperAdmin)
        {
            // 5. Verificar permiso de ver
            if (!string.IsNullOrEmpty(controlador))
            {
                var controladoresLibres = new[] { "home", "alertas", /* "movimientoscaja"*/ };

                bool esVendedorEnVentas = esVendedor && controlador == "ventas";

                if (!controladoresLibres.Contains(controlador) && !esSuperAdmin && !esVendedorEnVentas)
                {
                    // ← Auditoría requiere el permiso especial específico, no solo _ver
                    if (controlador == "auditoria")
                    {
                        bool tienePermisoAuditoria = usuario!.HasClaim(c =>
                            c.Type == "PermisoEspecial" && c.Value == "ver_auditoria");

                        if (!tienePermisoAuditoria)
                        {
                            tempData["ErrorMensaje"] = "No tienes permisos para acceder a este módulo.";
                            tempData["ErrorTipo"] = "Acceso denegado";
                            tempData["ErrorStatusCode"] = 403;

                            ((TempDataDictionary)tempData).Save();

                            context.Response.Redirect("/Home/Error");
                            return;
                        }
                    }
                    else
                    {
                        bool tienePermiso = usuario!.HasClaim(c => c.Value.ToLower() == $"{controlador}_ver");

                        if (!tienePermiso)
                        {
                            bool esAjax = context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                                          context.Request.ContentType?.Contains("application/json") == true;

                            if (esAjax)
                            {
                                context.Response.StatusCode = 403;
                                context.Response.ContentType = "application/json";
                                var htmlBody = $@"
                                    <div class='text-center py-2'>
                                        <div style='font-size:2.5rem; line-height:1;'>🚫</div>
                                        <h5 class='fw-bold mt-2 mb-1'>Acceso Denegado</h5>
                                        <p class='text-muted mb-0'>No tienes permisos para acceder a este módulo.</p>
                                    </div>";
                                await context.Response.WriteAsync(
                                    System.Text.Json.JsonSerializer.Serialize(new
                                    {
                                        exito = false,
                                        codigo = 403,
                                        mensaje = "No tienes permisos para acceder a este módulo.",
                                        htmlBody = htmlBody
                                    })
                                );
                                return;
                            }

                            tempData["ErrorMensaje"] = "No tienes permisos para acceder a este módulo.";
                            tempData["ErrorTipo"] = "Acceso denegado";
                            tempData["ErrorStatusCode"] = 403;

                            ((TempDataDictionary)tempData).Save();

                            context.Response.Redirect("/Home/Error");
                            return;
                        }
                    }
                }
            }
        }

        await _next(context);
    }
}

