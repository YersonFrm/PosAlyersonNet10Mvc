using FluentValidation;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Share.Validaciones;

public class CategoriasValidaciones : AbstractValidator<CategoriasViewModel>
{
    public CategoriasValidaciones()
    {
        RuleFor(x => x.Nombre)
           .NotEmpty().WithMessage("*Obligatorio")
           .MaximumLength(100).WithMessage("Máximo 100 caracteres.");
    }
}
