using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using PorAyG.Data.Extensiones;
using PosAlyersonNet10Mvc.Extensiones;
using PosAlyersonNet10Mvc.Helpers;
using PosAlyersonNet10Mvc.Middleware;
using PosAyG.Aplicacion.Extensiones;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Extensiones;
using PosAyG.Share.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios básicos MVC ─────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<ControllerDiscovery>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Usuarios/login";
    options.AccessDeniedPath = "/Home/AccesoDenegado";
    options.LogoutPath = "/Usuarios/CerrarSession";
});

// ── Registrar servicios ANTES de builder.Build() ──────────────────────────
builder.Services.AddSignalR();
builder.Services.AddScoped<IAlertasHub, AlertaHub>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISessionServicios, SessionServicios>();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<Usuarios>, CustomClaimsFactory>();

builder.Services
    .AddIdentity()
    .AddAutoMapper()
    .AddMemoryCacheServer()
    .AddFluentValidation()
    .AddDatabase(builder.Configuration)
    .AddArchivos(builder.Configuration)
    .AddServiciosEntidades()
    .AddServiciosAplicacion();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Identity y autorización
builder.Services.AddAuthorization();

// ── Build ─────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseMigrationsEndPoint();

app.MapHub<NotificacionHub>("/hubs/notificacion");



// ── Pipeline DESPUÉS de builder.Build() ───────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(builder.Configuration["ArchivosConfig:RutaBase"]!),
    RequestPath = "/Imagen"
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();


app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AutenticacionMiddleware>();

app.MapStaticAssets();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Usuarios}/{action=login}/{id?}");

    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");
});

app.MapRazorPages()
   .WithStaticAssets();

app.Run();