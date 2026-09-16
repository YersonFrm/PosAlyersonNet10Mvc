using Microsoft.AspNetCore.SignalR;
using PosAyG.Dominio.Interfaz;

namespace PosAlyersonNet10Mvc.Helpers;

public class AlertaHub : IAlertasRepositorio
{
    private readonly IHubContext<NotificacionHub> _hubContext;

    public AlertaHub(IHubContext<NotificacionHub> hubContext)
      => _hubContext = hubContext;

    public async Task EnviarNuevaAlertaAsync(object alerta)
        => await _hubContext.Clients.Group("Admins").SendAsync("NuevaAlerta", alerta);

    public async Task ActualizarContadorAsync(int total)
        => await _hubContext.Clients.Group("Admins").SendAsync("ActualizarContador", total);
}
