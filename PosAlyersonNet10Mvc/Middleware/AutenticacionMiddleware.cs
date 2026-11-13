using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Dominio.Interfaz;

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
        
        "/Catalogos",       

        "/Home/SinSucursal",
        "/Home/Error",
        "/Home/SeleccionarSucursal"
    ];


    public AutenticacionMiddleware(RequestDelegate next, ITempDataDictionaryFactory tempDataFactory)
    {
        _next = next;
        _tempDataFactory = tempDataFactory;
    }


    public async Task InvokeAsync(HttpContext context, ISessionServicios session, LinkGenerator linkGenerator)
    {
        var ruta = context.Request.Path.Value ?? string.Empty;
        var esRaiz = ruta == "/";

        // 1. Rutas excluidas y estáticos (la raíz NO se excluye: también debe tener sucursal)
        if (!esRaiz)
        {
            bool esExcluida = _rutasExactas.Any(r => ruta.Equals(r, StringComparison.OrdinalIgnoreCase))
                           || _rutasPrefijos.Any(r => ruta.StartsWith(r, StringComparison.OrdinalIgnoreCase));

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
        }

        // 2. Autenticación — ANTES de tocar resultado.Principal
        var resultado = await context.AuthenticateAsync();
        var autenticado = resultado.Succeeded && resultado.Principal?.Identity?.IsAuthenticated == true;
        var esAjax = EsAjax(context.Request);

        if (!autenticado)
        {
            if (esRaiz)
            {
                context.Response.Redirect("/Usuarios/Login");
                return;
            }

            if (esAjax)
            {
                await RechazarAjaxAsync(context, 401, "🔒", "Sesión Expirada",
                    "Por favor inicia sesión nuevamente para continuar.",
                    "Sesión expirada. Por favor inicia sesión nuevamente.");
                return;
            }

            RedirigirAError(context, 401, "Session Expirada",
                "Sesión expirada. Por favor inicia sesión nuevamente.");
            return;
        }

        var usuario = resultado.Principal!;
        var esSuperAdmin = usuario.HasClaim(c => c.Type == "superadministrador" && c.Value == "super_admin_control_total");

        // 3. Sucursal activa: TODOS deben tener una.
        //    SuperAdmin sin sucursales asignadas solo entra a Sucursales/Usuarios para crear la primera.
        var exentaDeSucursal = new[] { "/Home/Error", "/Alertas" }
            .Any(r => ruta.StartsWith(r, StringComparison.OrdinalIgnoreCase));

        if (!exentaDeSucursal)
        {
            var rutaBootstrap = esSuperAdmin &&
                (ruta.StartsWith("/Admin/Sucursales", StringComparison.OrdinalIgnoreCase) ||
                 ruta.StartsWith("/Admin/Usuarios", StringComparison.OrdinalIgnoreCase));

            // 3a. Ninguna sucursal asignada → no hay nada que elegir
            if (session.SinSucursalesAsignadas && !rutaBootstrap)
            {   
                if (esAjax)
                {
                    await RechazarAjaxAsync(context, 403, "🏢", "Sin Sucursal Asignada",
                        "No tienes una sucursal asignada. Contacta al administrador.",
                        "No tienes una sucursal asignada.");
                    return;
                }

                RedirigirAError(context, 403, "Sin sucursal",
                    "No tienes una sucursal asignada. Contacta al administrador.");
                return;
            }

            // 3b. Tiene asignadas pero no activa (no eligió, o la Session caducó) → elegir
            if (session.RequiereElegirSucursal)
            {
                if (esAjax)
                {
                    await RechazarAjaxAsync(context, 403, "🏢", "Elige una sucursal",
                        "Tu sesión no tiene sucursal activa. Elige una para continuar.",
                        "Debes elegir una sucursal para continuar.",
                        "/Home/SeleccionarSucursal");
                    return;
                }

                context.Response.Redirect("/Home/SeleccionarSucursal");
                return;
            }
        }

        // 4. Vendedor: solo POS. El SuperAdmin nunca queda restringido (aunque tenga caja asignada).
        var controlador = context.GetRouteValue("controller")?.ToString()?.ToLower();
        var accion = context.GetRouteValue("action")?.ToString()?.ToLower();

        if (esRaiz) { controlador = "home"; accion = "index"; }

        var esVendedor = !esSuperAdmin && EsVendedor(context);

        if (esVendedor && !VendedorPuedeAcceder(controlador, accion))
        {
            if (esAjax)
            {
                await RechazarAjaxAsync(context, 403, "🚫", "Acceso Denegado",
                    "Tu usuario solo puede operar en Ventas.",
                    "Tu usuario solo puede operar en Ventas.");
                return;
            }

            var destino = linkGenerator.GetPathByAction(context, "NuevaVenta", "Ventas", new { area = "Ventas" });

            if (destino == null)   // nunca redirigir a "/": el vendedor rebotaría en bucle
            {
                RedirigirAError(context, 403, "Acceso denegado", "Tu usuario solo puede operar en Ventas.");
                return;
            }

            context.Response.Redirect(destino);
            return;
        }

        // La raíz (dashboard) no pasa por la verificación de permisos
        if (esRaiz)
        {
            await _next(context);
            return;
        }

        if (!esSuperAdmin && !string.IsNullOrEmpty(controlador))
        {
            var controladoresLibres = new[] { "home", "alertas" };
            bool esVendedorEnVentas = esVendedor && controlador == "ventas";

            if (!controladoresLibres.Contains(controlador) && !esVendedorEnVentas)
            {
                // Auditoría exige el permiso especial, no basta con _ver
                bool tienePermiso = controlador == "auditoria"
                    ? usuario.HasClaim(c => c.Type == "PermisoEspecial"
                                         && c.Value.Equals(PermisosEspeciales.VerAuditoria, StringComparison.OrdinalIgnoreCase))
                    : usuario.HasClaim(c => c.Value.ToLower() == $"{controlador}_ver");

                if (!tienePermiso)
                {
                    if (esAjax)
                    {
                        await RechazarAjaxAsync(context, 403, "🚫", "Acceso Denegado",
                            "No tienes permisos para acceder a este módulo.",
                            "No tienes permisos para acceder a este módulo.");
                        return;
                    }

                    RedirigirAError(context, 403, "Acceso denegado",
                        "No tienes permisos para acceder a este módulo.");
                    return;
                }
            }
        }

        await _next(context);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────────
    private static bool EsAjax(HttpRequest req) =>
        req.Headers["X-Requested-With"] == "XMLHttpRequest" ||
        req.ContentType?.Contains("application/json") == true ||
        // fetch() no manda X-Requested-With; una navegación real siempre manda "navigate"
        (req.Headers.TryGetValue("Sec-Fetch-Mode", out var modo) && modo != "navigate");

    private static Task RechazarAjaxAsync(HttpContext ctx, int codigo, string icono, string titulo,
                                          string detalle, string mensaje, string? redirectUrl = null)
    {
        ctx.Response.StatusCode = codigo;
        ctx.Response.ContentType = "application/json";

        var htmlBody = $@"
        <div class='text-center py-2'>
            <div style='font-size:2.5rem; line-height:1;'>{icono}</div>
            <h5 class='fw-bold mt-2 mb-1'>{titulo}</h5>
            <p class='text-muted mb-0'>{detalle}</p>
        </div>";

        return ctx.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
        {
            exito = false,
            codigo,
            mensaje,
            htmlBody,
            redirectUrl
        }));
    }

    private void RedirigirAError(HttpContext ctx, int codigo, string tipo, string mensaje)
    {
        var tempData = _tempDataFactory.GetTempData(ctx);   // ← ya no se crea en cada request
        tempData["ErrorMensaje"] = mensaje;
        tempData["ErrorTipo"] = tipo;
        tempData["ErrorStatusCode"] = codigo;
        ((TempDataDictionary)tempData).Save();

        ctx.Response.Redirect("/Home/Error");
    }

    // ── Alcance del vendedor ────────────────────────────────────────────────────
    // Controladores completos
    private static readonly HashSet<string> _controladoresVendedor =
        new(StringComparer.OrdinalIgnoreCase) { "ventas", "alertas" };

    // Acciones puntuales de otros controladores que el POS llama por debajo ("controlador/accion")
    private static readonly HashSet<string> _accionesVendedor =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "cotizaciones/aceptadasporsucursal",
            "cotizaciones/obteneritemsparaventa",
            "clientes/mantenimiento"
        };

    // Home: solo lo imprescindible. El dashboard (Index, ObtenerDatos) queda fuera.
    private static readonly HashSet<string> _accionesHomeVendedor =
        new(StringComparer.OrdinalIgnoreCase) { "error", "seleccionarsucursal" };

    private static bool EsVendedor(HttpContext ctx) =>
        bool.TryParse(ctx.Session.GetString("IsVendedor"), out var v) && v;

    private static bool VendedorPuedeAcceder(string? controlador, string? accion)
    {
        if (string.IsNullOrEmpty(controlador)) return true;   // sin controlador: esta regla no aplica
        if (_controladoresVendedor.Contains(controlador)) return true;

        if (string.Equals(controlador, "home", StringComparison.OrdinalIgnoreCase))
            return accion != null && _accionesHomeVendedor.Contains(accion);

        return accion != null && _accionesVendedor.Contains($"{controlador}/{accion}");
    }

}

