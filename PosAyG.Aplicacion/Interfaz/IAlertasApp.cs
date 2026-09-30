using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PosAyG.Aplicacion.Interfaz;

public interface IAlertasApp
{
    Task AddAlertas(AlertaTipoEnum tipo, string mensaje, string icono = "ti ti-bell", string color = "warning", string? url = null);
    Task<IEnumerable<Alerta>> GetAlertasNoLeidas();
    Task MarcarAlertaLeida(Guid Id);
    Task MarcarTodasAlertasLeidas();
}
