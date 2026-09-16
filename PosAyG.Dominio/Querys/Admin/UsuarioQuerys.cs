namespace PosAyG.Dominio.Querys.Admin;

public class UsuarioQuerys
{
    public Guid Id { get; set; }
    public string NombreCompleto { get; set; }
    public string Email { get; set; }
    public string NombreRol { get; set; }
    public bool Activo { get; set; }
    public bool lockoutEnabled { get; set; }
    public DateTime CreadoEn { get; set; }
}
