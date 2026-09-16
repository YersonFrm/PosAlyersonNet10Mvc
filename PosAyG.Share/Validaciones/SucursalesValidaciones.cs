using FluentValidation;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Share.Validaciones;

public class SucursalesValidaciones : AbstractValidator<SucursalesViewModel>
{
    public SucursalesValidaciones()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(150).WithMessage("Máximo 150 caracteres.")
            .OverridePropertyName("Nombre");

        RuleFor(x => x.RNC)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(20).WithMessage("Máximo 20 caracteres.")
            .OverridePropertyName("RNC");

        RuleFor(x => x.Direccion)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(300).WithMessage("Máximo 300 caracteres.")
            .OverridePropertyName("Dirección");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("*Obligatorio")
            .Matches(@"^\d{3}-\d{3}-\d{4}$").WithMessage("Formato requerido: 000-000-0000.")
            .OverridePropertyName("Teléfono");

        RuleFor(x => x.Email)
            .Must(email => string.IsNullOrWhiteSpace(email) || email.Contains("@"))
            .WithMessage("Formato incorrecto.")
            .OverridePropertyName("Email");

        RuleFor(x => x.Slogan)
            .MaximumLength(200).WithMessage("Máximo 200 caracteres.")
            .OverridePropertyName("Slogan");
    }
}