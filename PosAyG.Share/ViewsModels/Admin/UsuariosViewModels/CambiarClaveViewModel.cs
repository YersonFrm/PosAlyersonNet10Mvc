using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;

public class CambiarClaveViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Obligatrio")]
    [Display(Name = "Contraseña anterior:")]
    [DataType(DataType.Password)]
    public string ClaveAnterior { get; set; }

    // Opcional: solo se cambia si se llena
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    [DataType(DataType.Password)]
    public string NuevaPassword { get; set; }

    [Compare("NuevaPassword", ErrorMessage = "Las contraseñas no coinciden")]
    [DataType(DataType.Password)]
    public string ConfirmarPassword { get; set; }
}
