using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace PosAlyersonNet10Mvc.Helpers;

[Authorize]
public class NotificacionHub : Hub
{
    private bool TienePermiso()
    {
        return Context.User?.HasClaim(c => c.Type == "EsSuperAdmin" && c.Value == "true") == true ||
               Context.User?.HasClaim(c => c.Type == "PermisoEspecial" && c.Value == "ver_reportes_todas_sucursales") == true;
    }

    public override async Task OnConnectedAsync()
    {
        if (TienePermiso())
            await Groups.AddToGroupAsync(Context.ConnectionId, "Admin");

        //var sucursalId = Context.User?.FindFirst("SucursalId")?.Value;

        //if (!string.IsNullOrEmpty(sucursalId))
        //    await Groups.AddToGroupAsync(Context.ConnectionId, $"Sucursal_{sucursalId}");

        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (TienePermiso())
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Admin");

        //var sucursalId = Context.User?.FindFirst("SucursalId")?.Value;

        //if (!string.IsNullOrEmpty(sucursalId))
        //    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Sucursal_{sucursalId}");

        await base.OnDisconnectedAsync(exception);
    }
}
