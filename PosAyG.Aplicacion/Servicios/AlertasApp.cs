using AutoMapper;
using PorAyG.Dominio.Interfaz;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PosAyG.Aplicacion.Servicios;

public class AlertasApp : BaseValidationAplicacion, IAlertasApp
{
    private readonly IMapper _mapper;
    private readonly IAlertasRepositorio _alertasRepositorio;

    public AlertasApp(IMapper mapper, IAlertasRepositorio alertasRepositorio)
    {
        _mapper = mapper;
        _alertasRepositorio = alertasRepositorio;
    }

    public async Task<IEnumerable<Alerta>> GetAlertasNoLeidas() =>
        await _alertasRepositorio.GetAlertasNoLeidas();

    public async Task AddAlertas(AlertaTipoEnum tipo,
                                string mensaje,
                                string icono = "ti ti-bell",
                                string color = "warning",
                                string? url = null) =>
        await _alertasRepositorio.AddAlerta(tipo, mensaje, icono, color, url);

    public async Task MarcarAlertaLeida(Guid Id) =>
        await _alertasRepositorio.MarcarLeida(Id);

    public async Task MarcarTodasAlertasLeidas() =>
        await _alertasRepositorio.MarcarTodasLeidas();

}
