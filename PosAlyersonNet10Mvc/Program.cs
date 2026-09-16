using PorAyG.Data.Extensiones;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Extensiones;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Alertas hub
// Servicios Internos de web
builder.Services.AddSignalR();
builder.Services.AddScoped<IAlertasRepositorio, AlertaHub>();

builder.Services
    .AddAutoMapper()
    .AddFluentValidation()
    .AddDatabase(builder.Configuration)  
    .AddServiciosEntidades();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
