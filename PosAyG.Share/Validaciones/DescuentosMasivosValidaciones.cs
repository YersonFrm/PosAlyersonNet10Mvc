using FluentValidation;
using PosAyG.Dominio.Enums;
using PosAyG.Share.Ventas.Ventas;

namespace PosAyG.Share.Validaciones;

public class DescuentosMasivosValidaciones : AbstractValidator<DescuentoMasivoViewModel>
{
    public DescuentosMasivosValidaciones()
    {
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

        RuleFor(x => x.ProductoSucursalIds)
            .Must(producto => producto != null && producto.Count > 0)
            .WithMessage("Debe elegir al menos un (1) producto");
    }
}
