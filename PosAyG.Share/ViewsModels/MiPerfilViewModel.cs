using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels;

public class MiPerfilViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Nombre completo:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public string NombreCompleto { get; set; }

    [Display(Name = "Usuario:")]
    public string UserName { get; set; } // ← solo lectura, no editable

    [Display(Name = "Email:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [EmailAddress(ErrorMessage = "Formato incorrecto.")]
    public string Email { get; set; }

    [Display(Name = "Teléfono:")]
    public string? Telefono { get; set; }

    [Display(Name = "Nueva contraseña:")]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Display(Name = "Confirmar contraseña:")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    public string? ConfirmarPassword { get; set; }
}
