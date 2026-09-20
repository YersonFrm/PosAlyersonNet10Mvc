using FluentValidation;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Share.Validaciones;

public class ProductosValidaciones : AbstractValidator<ProductosViewModel>
{
    public ProductosValidaciones()

    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("Requerido.")
            .MaximumLength(100).WithMessage("El nombre no puede exceder 100 caracteres.")
            .OverridePropertyName("Nombre");

        RuleFor(x => x.CategoriaId)
            .NotEmpty().WithMessage("Requerida.")
            .OverridePropertyName("Categoria");

        RuleFor(x => x.ProveedorId)
            .NotEmpty().WithMessage("Requerido.")
            .OverridePropertyName("Proveedor");

        RuleFor(x => x.UnidadMedida)
            .IsInEnum().WithMessage("Requerida.")
            .OverridePropertyName("Unidad de medida");

        RuleFor(x => x.PrecioCompra)
            .GreaterThan(0).WithMessage("Debe ser mayor a 0.00.")
            .OverridePropertyName("Precio de compra");

        RuleFor(x => x.PrecioVenta)
            .GreaterThan(0).WithMessage("Debe ser mayor a 0.00.")
            .GreaterThan(x => x.PrecioCompra)
            .OverridePropertyName("Precio de venta")
            .WithMessage("Debe ser mayor al precio de compra.");

        RuleFor(x => x.SucursalesProducto)
            .Must(sucursales => sucursales != null && sucursales.Count > 0 &&
                                 sucursales.Any(s => s.Estado || s.Id != Guid.Empty))
            .WithMessage("Debe elegir al menos una (1) sucursal");

        //RuleFor(x => x.StockActual)
        //    .GreaterThanOrEqualTo(0).WithMessage("No puede ser negativo.")
        //    .OverridePropertyName("Cant. Actual");

        //RuleFor(x => x.StockVenta)
        //    .GreaterThanOrEqualTo(0).WithMessage("No puede ser negativo.")
        //    .OverridePropertyName("Cant. Venta");

        //RuleFor(x => x.StockMinimo)
        //    .GreaterThanOrEqualTo(0).WithMessage("No puede ser negativo.")
        //    .OverridePropertyName("Cant. Minima");
    }
}


