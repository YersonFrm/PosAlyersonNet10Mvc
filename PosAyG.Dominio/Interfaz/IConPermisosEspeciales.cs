namespace PosAyG.Dominio.Interfaz;

public interface IConPermisosEspeciales
{
    List<string> PermisosEspeciales { get; set; }
    List<string> PermisosConcedibles { get; set; }
}
