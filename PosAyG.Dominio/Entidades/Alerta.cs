using PosAyG.Dominio.Enums;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Alerta
{
    [Key]
    public Guid Id { get; set; }
    public AlertaTipoEnum Tipo { get; set; }
    public string Mensaje { get; set; } = null!;
    public string? Icono { get; set; } 
    public string? Color { get; set; }
    public string? Url { get; set; }
    public bool Leida { get; set; }
    public DateTime FechaCreacion { get; set; }
}
