using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas.Ventas;

public class AnularVentaViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string Motivo { get; set; }
}