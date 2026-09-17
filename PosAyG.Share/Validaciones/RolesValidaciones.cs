using FluentValidation;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;

namespace PosAyG.Share.Validaciones;

public class RolesValidaciones : AbstractValidator<RolesViewModel>
{
    public RolesValidaciones()
    {
        RuleFor(x => x.Name)
           .NotEmpty().WithMessage("*Obligatorio")
           .MaximumLength(100).WithMessage("Máximo 100 caracteres.");
    }
}
