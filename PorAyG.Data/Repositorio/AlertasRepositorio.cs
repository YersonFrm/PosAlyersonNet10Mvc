using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class AlertasRepositorio : IAlertasRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly IAlertasRepositorio _alertaHub;

    public AlertasRepositorio(ApplicationDbContext context, IAlertasRepositorio alertaHub)
    {
        _context = context;
        _alertaHub = alertaHub;
    }

    public async Task<IEnumerable<Alerta>> ObtenerNoLeidas()
        => await _context.Alertas
            .Where(x => !x.Leida)
            .OrderByDescending(x => x.FechaCreacion)
            .ToListAsync();

    public async Task<int> ContarNoLeidas()
        => await _context.Alertas.CountAsync(x => !x.Leida);

    public async Task MarcarLeida(Guid id)
    {
        var alerta = await _context.Alertas.FindAsync(id);
        if (alerta == null) return;
        alerta.Leida = true;
        await _context.SaveChangesAsync();
        await _alertaHub.ActualizarContadorAsync(await ContarNoLeidas());
    }

    public async Task MarcarTodasLeidas()
    {
        var alertas = await _context.Alertas
            .Where(x => !x.Leida)
            .ToListAsync();
        alertas.ForEach(x => x.Leida = true);
        await _context.SaveChangesAsync();
    }

    // ← Método genérico que cualquier módulo puede llamar
    public async Task Crear(
        AlertaTipoEnum tipo,
        string mensaje,
        string icono = "ti ti-bell",
        string color = "warning",
        string? url = null)
    {
        // Evitar duplicados
        var existe = await _context.Alertas.AnyAsync(x =>
            !x.Leida &&
            x.Tipo == tipo &&
            x.Mensaje == mensaje);

        if (existe) return;

        var alerta = new Alerta
        {
            Id = Guid.NewGuid(),
            Tipo = tipo,
            Mensaje = mensaje,
            Icono = icono,
            Color = color,
            Url = url,
            Leida = false,
            FechaCreacion = DateTime.Now
        };

        await _context.Alertas.AddAsync(alerta);
        await _context.SaveChangesAsync();

        // ← Notificar solo al grupo Admins en tiempo real
        await _alertaHub.EnviarNuevaAlertaAsync(new
        {
            id = alerta.Id,
            tipo = alerta.Tipo.ToString(),
            mensaje = alerta.Mensaje,
            icono = alerta.Icono,
            color = alerta.Color,
            url = alerta.Url,
            fecha = alerta.FechaCreacion.ToString("dd/MM/yyyy HH:mm")
        });
    }

    public Task ActualizarContadorAsync(int total)
    {
        throw new NotImplementedException();
    }

    public Task EnviarNuevaAlertaAsync(object alerta)
    {
        throw new NotImplementedException();
    }
}
