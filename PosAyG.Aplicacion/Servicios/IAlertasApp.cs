using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PosAyG.Aplicacion.Servicios;

public interface IAlertasApp
{
    Task AddAlertas(AlertaTipoEnum tipo, string mensaje, string icono = "ti ti-bell", string color = "warning", string? url = null);
    Task<IEnumerable<Alerta>> GetAlertasNoLeidas();
}
