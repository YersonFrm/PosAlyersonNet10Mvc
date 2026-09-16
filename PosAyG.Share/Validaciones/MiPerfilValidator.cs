using FluentValidation;
using PosAyG.Share.ViewsModels;

namespace PosAyG.Share.Validaciones;

public class MiPerfilValidator : AbstractValidator<MiPerfilViewModel>
{
    public MiPerfilValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es obligatorio.")
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El email es obligatorio.")
            .EmailAddress().WithMessage("El formato del email no es válido.");

        RuleFor(x => x.Telefono)
            .MaximumLength(15);

        // ← Solo valida la contraseña SI el usuario escribió algo
        When(x => !string.IsNullOrEmpty(x.Password), () =>
        {
            RuleFor(x => x.Password)
                .MinimumLength(8).WithMessage("La contraseña debe tener al menos 8 caracteres.");

            RuleFor(x => x.ConfirmarPassword)
                .NotEmpty().WithMessage("Debes confirmar la nueva contraseña.")
                .Equal(x => x.Password).WithMessage("Las contraseñas no coinciden.");
        });
    }
}
