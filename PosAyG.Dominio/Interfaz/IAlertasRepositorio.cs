using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;

namespace PosAyG.Dominio.Interfaz;

public interface IAlertasRepositorio
{
    Task ActualizarContadorAsync(int total);
    Task EnviarNuevaAlertaAsync(object alerta);

}
