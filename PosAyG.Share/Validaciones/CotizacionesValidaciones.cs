using FluentValidation;
using PosAyG.Share.Ventas.Cotizaciones;

namespace PosAyG.Share.Validaciones;

public class CotizacionesValidaciones : AbstractValidator<CotizacionesViewModel>
{
    public CotizacionesValidaciones()
    {
        RuleFor(x => x.ClienteId)
            .NotEqual(Guid.Empty)
            .WithMessage("Debe seleccionar un cliente.");

        RuleFor(x => x.SucursalId)
            .NotEqual(Guid.Empty)
            .WithMessage("Debe seleccionar una sucursal.");

        RuleFor(x => x.FechaVencimiento)
            .GreaterThan(DateTime.Now)
            .WithMessage("La fecha de vencimiento debe ser posterior a hoy.");

        RuleFor(x => x.CondicionesPago)
            .MaximumLength(300)
            .WithMessage("Las condiciones de pago no pueden exceder 300 caracteres.");

        RuleFor(x => x.Notas)
            .MaximumLength(500)
            .WithMessage("Las notas no pueden exceder 500 caracteres.");

        RuleFor(x => x.Detalles)
            .NotEmpty()
            .WithMessage("La cotización debe tener al menos un producto.");

        RuleForEach(x => x.Detalles).ChildRules(detalle =>
        {
            detalle.RuleFor(d => d.Cantidad)
                .GreaterThan(0)
                .WithMessage("La cantidad debe ser mayor a 0.");

            detalle.RuleFor(d => d.PrecioUnitario)
                .GreaterThanOrEqualTo(0)
                .WithMessage("El precio unitario no puede ser negativo.");
        });
    }
}