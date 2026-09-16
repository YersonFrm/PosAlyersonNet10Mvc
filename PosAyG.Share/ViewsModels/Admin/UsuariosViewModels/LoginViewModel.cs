using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Nombre de Usuario:")]
    public string UserName { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Display(Name = "Contraseña:")]
    public string PassWord { get; set; }

    public bool Recordar { get; set; }  
}
