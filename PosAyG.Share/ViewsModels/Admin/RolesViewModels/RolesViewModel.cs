using PosAyG.Dominio.Request.Roles;
using System.ComponentModel.DataAnnotations;
namespace PosAyG.Share.ViewsModels.Admin.RolesViewModels;

public class RolesViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Obligatorio.")]
    [Display(Name = "Nombre:")]
    public string? Name { get; set; }

    [Display(Name = "Estado:")]
    public bool Estado { get; set; } = true;

    public List<ControllerAccionesRequest>? Modulos { get; set; }
}
