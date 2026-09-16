using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Proveedores
{
    [Key]
    public Guid Id { get; set; }
    public string RazonSocial { get; set; } = null!;
    public string Rnc { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Email { get; set; }
    public string CondicionPago { get; set; } = null!;
    public bool Estado { get; set; }

    // Navigation
    public ICollection<Productos>? Productos { get; set; }
}
