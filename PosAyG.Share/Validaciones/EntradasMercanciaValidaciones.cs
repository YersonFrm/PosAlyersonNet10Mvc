using FluentValidation;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Share.Validaciones;

public class EntradasMercanciaValidaciones : AbstractValidator<EntradaMercanciaViewModel>
{
    public EntradasMercanciaValidaciones()
    {
        RuleFor(x => x.ProveedorId)
            .NotEmpty().WithMessage("*Obligatorio")
            .OverridePropertyName("Proveedor");

        RuleFor(x => x.NumeroFactura)
            .NotEmpty().WithMessage("*Obligatorio")
            .MaximumLength(50).WithMessage("Máximo 50 caracteres.")
            .OverridePropertyName("Número de Factura");

        RuleFor(x => x.Fecha)
            .NotEmpty().WithMessage("*Obligatorio")
            .LessThanOrEqualTo(DateTime.Now).WithMessage("La fecha no puede ser futura.")
            .OverridePropertyName("Fecha");

        RuleFor(x => x.Detalles)
            .NotEmpty().WithMessage("Debe agregar al menos un producto.")
            .OverridePropertyName("Detalles");

        RuleForEach(x => x.Detalles).ChildRules(detalle =>
        {
            detalle.RuleFor(x => x.ProductoId)
                .NotEmpty().WithMessage("*Obligatorio")
                .OverridePropertyName("Producto");

            detalle.RuleFor(x => x.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a 0.")
                .OverridePropertyName("Cantidad");

            detalle.RuleFor(x => x.CostoUnitario)
                .GreaterThan(0).WithMessage("El costo debe ser mayor a 0.")
                .OverridePropertyName("Costo Unitario");
        });
    }
}
