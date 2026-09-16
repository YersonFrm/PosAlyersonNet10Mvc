namespace PosAyG.Dominio.Entidades;

public class Auditoria
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string NombreUsuario { get; set; } = null!; // ← snapshot, por si el usuario se elimina después
    public string Accion { get; set; } = null!; // "Crear", "Editar", "Eliminar"
    public string Entidad { get; set; } = null!; // nombre de la tabla/entidad afectada
    public string? EntidadId { get; set; } // el Id del registro afectado (string por flexibilidad de tipos)
    public string? ValoresAntes { get; set; } // JSON, null si es Crear
    public string? ValoresDespues { get; set; } // JSON, null si es Eliminar
    public DateTime Fecha { get; set; }
    public string? IpAddress { get; set; }

    // navegacion
    public Usuarios? Usuario { get; set; }
}
