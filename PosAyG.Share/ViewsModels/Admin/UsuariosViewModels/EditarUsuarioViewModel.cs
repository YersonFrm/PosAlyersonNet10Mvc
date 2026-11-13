using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;

public class EditarUsuarioViewModel : IConPermisosEspeciales
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Oblitagorio")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres")]
    [Display(Name = "Nombre completo:")]
    public string NombreCompleto { get; set; }

    [Required(ErrorMessage = "*Oblitagorio")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres")]
    [Display(Name = "Nombre usuario:")]
    public string UserName { get; set; }

    [Display(Name = "Email:")]
    [EmailAddress(ErrorMessage = "Email es invalido")]
    public string? Email { get; set; }

    [Display(Name = "Telefono:")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "*Oblitagorio")]
    [Display(Name = "Perfil:")]
    public Guid RolId { get; set; }

    // Para llenar el select de roles en la vista
    public IEnumerable<SelectListItem>? Roles { get; set; }
    public List<Guid> SucursalesAsignadas { get; set; } = new();
    public List<string> PermisosEspeciales { get; set; } = new();
    public List<string> PermisosConcedibles { get; set; } = new();
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }

}
