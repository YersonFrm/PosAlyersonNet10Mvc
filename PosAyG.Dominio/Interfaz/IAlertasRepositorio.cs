using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PorAyG.Dominio.Interfaz;

public interface IAlertasRepositorio
{
    Task AddAlerta(AlertaTipoEnum tipo,
                   string mensaje,
                   string icono = "ti ti-bell",
                   string color = "warning",
                   string? url = null);
    Task<IEnumerable<Alerta>> GetAlertasNoLeidas();
    Task MarcarLeida(Guid id);
    Task MarcarTodasLeidas();
}
