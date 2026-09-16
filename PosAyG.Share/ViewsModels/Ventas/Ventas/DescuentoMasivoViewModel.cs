using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas.Ventas;

public class DescuentoMasivoViewModel
{
    [Display(Name = "Tipo de descuento")]
    [Required(ErrorMessage = "*Obligatorio")]
    public string Tipo { get; set; }

    [Display(Name = "Valor")]
    [Required(ErrorMessage = "*Obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    public decimal Valor { get; set; }

    [Display(Name = "Fecha de expiración")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime FechaExpiracion { get; set; }

    public List<Guid> ProductoSucursalIds { get; set; } = new();
}
