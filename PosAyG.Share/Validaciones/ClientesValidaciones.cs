using FluentValidation;
using PosAyG.Share.ViewsModels;

namespace PosAyG.Share.Validaciones;

public class ClientesValidaciones : AbstractValidator<ClientesViewModel>
{
    public ClientesValidaciones()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(100).WithMessage("Máximo 100 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(12).WithMessage("Máximo 12 caracteres")
            .Matches(@"^\d{3}-\d{3}-\d{4}$").WithMessage("Formato requerido: 000-000-0000.")
            .OverridePropertyName("Teléfono");

        RuleFor(x => x.RncCedula)
            .NotEmpty().WithMessage("*Obligatorio")
            .Matches(@"^\d{3}-\d{7}-\d{1}$")
                .WithMessage("Formato de incorrecto")
                .OverridePropertyName("Cédula");

        //.Must(CedulaValidator.EsCedulaValida)
        //    .WithMessage("La cédula no es válida");


        RuleFor(x => x.Email)
            .Must(email => string.IsNullOrWhiteSpace(email) || email.Contains("@"))
            .WithMessage("Formato incorrecto.").OverridePropertyName("Email");


    }
}
