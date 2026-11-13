using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;

public class UsuariosViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "El nombre es requerido")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres")]
    public string Apellido { get; set; } = null!;

    [Required(ErrorMessage = "*Obligatorio")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "*Obligatorio")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required(ErrorMessage = "Confirme la contraseña")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    public string ConfirmarPassword { get; set; } = null!;

    [Required(ErrorMessage = "El rol es requerido")]
    public Guid RolId { get; set; }

    // Para llenar el select de roles en la vista
    public IEnumerable<SelectListItem>? Roles { get; set; }

    public List<string> PermisosEspeciales { get; set; } = new();
    public List<Guid> SucursalesAsignadas { get; set; } = new();
    public List<string> PermisosConcedibles { get; set; } = new();   // lo llena el controlador
}
