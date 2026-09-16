namespace PosAyG.Dominio.Querys.Admin;

public class AuditoriaQuerys
{
    public Guid Id { get; set; }
    public string? NombreUsuario { get; set; }
    public string? Accion { get; set; }
    public string? Entidad { get; set; }
    public string? EntidadId { get; set; }
    public DateTime Fecha { get; set; }
    public string? IpAddress { get; set; }
}
