namespace PosAyG.Dominio.Request.Roles;

public class ControllerAccionesRequest
{
    public Type? Tipo { get; set; }
    public string NombreModulo { get; set; }
    public string NombreController { get; set; }
    public string? AreaModulo { get; set; }
    public int OrdenModulo { get; set; }
    public string? AreaController { get; set; }
    public bool EsVisible { get; set; }
    public PermisoAccionesRequest Permisos { get; set; } = new();

}

