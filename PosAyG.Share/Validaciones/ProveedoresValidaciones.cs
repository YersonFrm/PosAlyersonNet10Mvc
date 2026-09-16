using FluentValidation;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Share.Validaciones;

public class ProveedoresValidaciones : AbstractValidator<ProveedoresViewModel>
{
    public ProveedoresValidaciones()
    {
        RuleFor(x => x.RazonSocial)
        .NotEmpty().WithMessage("*Obligatorio")
        .MaximumLength(100).WithMessage("Máximo 100 caracteres.")
        .OverridePropertyName("Nombre");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(12).WithMessage("Máximo 12 caracteres")
            .Matches(@"^\d{3}-\d{3}-\d{4}$").WithMessage("Formato requerido: 000-000-0000.")
            .OverridePropertyName("Teléfono");

        RuleFor(x => x.Rnc)
            .NotEmpty().WithMessage("*Obligatorio")
            .Matches(@"^\d{1}-\d{2}-\d{5}-\d{1}$")
                .WithMessage("Formato de incorrecto")
                .OverridePropertyName("RNC");

        RuleFor(x => x.Email)
            .Must(email => string.IsNullOrWhiteSpace(email) || email.Contains("@"))
            .WithMessage("Formato incorrecto.").OverridePropertyName("Email");

        RuleFor(x => x.CondicionPago)
            .MaximumLength(150).WithMessage("Máximo 150 caracteres.")
            .OverridePropertyName("Condicion de pago");

    }
}
