using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Categorias
{
    [Key]
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public Guid? PadreId { get; set; }
    public string? Icono { get; set; }
    public bool Estado { get; set; }

    // Navigation
    public Categorias? Padre { get; set; }
    public ICollection<Categorias>? SubCategorias { get; set; }
    public ICollection<Productos>? Productos { get; set; }

}
