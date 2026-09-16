using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Inventario;

public class ProveedoresViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Nombre:")]
    [Required(ErrorMessage = "*Obligatorio.")]
    public string RazonSocial { get; set; }

    [Display(Name = "RNC:")]
    [Required(ErrorMessage = "*Obligatorio.")]
    public string Rnc { get; set; }

    [Display(Name = "Telefono:")]
    [Required(ErrorMessage = "*Obligatorio.")]
    public string Telefono { get; set; }

    [Display(Name = "Email:")]
    public string? Email { get; set; }

    [Display(Name = "Condiciones de pagos:")]
    public string? CondicionPago { get; set; }

    [Display(Name = "Estado:")]
    public bool Estado { get; set; } = true;

    // Navigation
    public ICollection<ProductosViewModel> Productos { get; set; }
}
