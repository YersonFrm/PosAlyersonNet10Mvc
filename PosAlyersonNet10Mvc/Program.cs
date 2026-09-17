using PorAyG.Data.Extensiones;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Extensiones;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Extensiones;
using PosAyG.Share.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ── Servicios básicos MVC ─────────────────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddScoped<ControllerDiscovery>();


// ── Registrar servicios ANTES de builder.Build() ──────────────────────────
builder.Services.AddSignalR();
builder.Services.AddScoped<IAlertasRepositorio, AlertaHub>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ISessionServicios, SessionServicios>();

builder.Services
    .AddAutoMapper()
    .AddFluentValidation()
    .AddDatabase(builder.Configuration)
    .AddServiciosEntidades()
    .AddServiciosAplicacion();

// Identity y autorización
builder.Services.AddAuthorization();

// ── Build ─────────────────────────────────────────────────────────────────
var app = builder.Build();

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

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<NotificacionHub>("/hubs/notificaciones");

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();