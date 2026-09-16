namespace PosAyG.Share.ViewsModels.Admin;

public class AuditoriaDetalleViewModel
{
    public Guid Id { get; set; }
    public string NombreUsuario { get; set; } = null!;
    public string Accion { get; set; } = null!;
    public string Entidad { get; set; } = null!;
    public string? EntidadId { get; set; }
    public string? ValoresAntes { get; set; }
    public string? ValoresDespues { get; set; }
    public DateTime Fecha { get; set; }
    public string? IpAddress { get; set; }
}
