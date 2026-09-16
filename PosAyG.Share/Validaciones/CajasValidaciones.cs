using FluentValidation;
using PosAyG.Share.Ventas;

namespace PosAyG.Share.Validaciones;

public class CajasValidaciones : AbstractValidator<CajasViewModel>
{
    public CajasValidaciones()
    {
        RuleFor(x => x.Nombre)
           .NotEmpty().WithMessage("El nombre de la caja es requerido.")
           .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.");
    }
}
