using FluentValidation;
using PosAyG.Dominio.Enums;
using PosAyG.Share.Ventas.Ventas;

namespace PosAyG.Share.Validaciones;

public class DescuentosValidaciones : AbstractValidator<DescuentosViewModel>
{
    public DescuentosValidaciones()
    {
        RuleFor(x => x.ProductoSucursalId)
            .NotEmpty().WithMessage("*Obligatorio")
            .OverridePropertyName("ProductoSucursales");

        RuleFor(x => x.Valor)
            .GreaterThan(0).WithMessage("El valor debe ser mayor a 0.")
            .OverridePropertyName("Valor");

        RuleFor(x => x.Valor)
            .LessThanOrEqualTo(100)
            .When(x => x.Tipo == TipoDescuentoEnum.Porcentaje.ToString())
            .WithMessage("El porcentaje no puede ser mayor a 100%.")
            .OverridePropertyName("Valor");

        RuleFor(x => x.FechaExpiracion)
            .GreaterThan(DateTime.Now).WithMessage("La fecha de expiración debe ser mayor a hoy.")
            .OverridePropertyName("Fecha de expiración");
    }
}