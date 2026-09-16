namespace PosAyG.Share.ViewsModels.Admin;

public class ControllerAccionesViewModel
{    
    public Type? Tipo { get; set; }
    public string NombreModulo { get; set; } = null!;
    public string NombreController { get; set; } = null!;
    public string? AreaModulo { get; set; }
    public int OrdenModulo { get; set; }
    public string? AreaController { get; set; }
    public bool EsVisible { get; set; }
    public PermisoAcciones Permisos { get; set; } = new();

}

public class PermisoAcciones
{
    public string? Ver { get; set; }
    public string? Crear { get; set; }
    public string? Editar { get; set; }
    public string? Desactivar { get; set; }
}
