using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Models._4.__ViewsModels;

public class CrearUsuarioViewModel : IConPermisosEspeciales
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

    [EmailAddress(ErrorMessage = "Email no válido")]
    [Display(Name = "Email:")]
    public string? Email { get; set; }

    [EmailAddress(ErrorMessage = "Telfono:")]
    public string? Telefono { get; set; }


    [Display(Name = "Contraseña:")]
    [Required(ErrorMessage = "*Oblitagorio")]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Display(Name = "Repetir contraseña:")]
    [Required(ErrorMessage = "*Oblitagorio")]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    public string ConfirmarPassword { get; set; }

    [Required(ErrorMessage = "*Oblitagorio")]
    [Display(Name = "Perfil:")]
    public Guid RolId { get; set; }

    // Para llenar el select de roles en la vista
    public IEnumerable<SelectListItem>? Roles { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }

    public List<Guid> SucursalesAsignadas { get; set; } = new();
    public List<string> PermisosEspeciales { get; set; } = new();
    public List<string> PermisosConcedibles { get; set; } = new();

}
