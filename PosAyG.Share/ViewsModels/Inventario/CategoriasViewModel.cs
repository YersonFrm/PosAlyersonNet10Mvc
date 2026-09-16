using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Inventario;

public class CategoriasViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Obligatorio")]
    [Display(Name = "Nombre:")]
    public string Nombre { get; set; }
    public string? NombrePadre { get; set; }

    [Display(Name = "Sub categoria:")]
    public Guid? PadreId { get; set; }
    public string? Icono { get; set; }

    [Display(Name = "Estado:")]
    public bool Estado { get; set; } = true;
    public IEnumerable<SelectListItem>? ListaCategorias { get; set; }

}
