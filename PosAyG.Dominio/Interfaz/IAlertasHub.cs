using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IAlertasHub
{
    Task ActualizarContadorAsync(int total);
    Task EnviarNuevaAlertaAsync(object alerta);
}
