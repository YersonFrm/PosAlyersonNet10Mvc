namespace PosAyG.Dominio.Helpers;

/// <summary>Resultado del cálculo de una línea de venta (valores ya redondeados a 2 decimales).</summary>
public record LineaVentaCalculada(
    decimal PrecioOriginal,    // precio de lista por unidad
    decimal PrecioUnitario,    // precio por unidad ya con descuento
    decimal DescuentoLinea,    // (original - unitario) * cantidad
    decimal Subtotal,          // original * cantidad (sin descuento)
    decimal Itbis,             // porcentaje
    decimal MontoItbis);       // sobre el precio con descuento * cantidad

public record TotalesVenta(
    decimal Subtotal,
    decimal DescuentoProductos,
    decimal DescuentoGlobal,
    decimal Impuestos,
    decimal Total);

/// <summary>
/// Fórmulas de la venta, idénticas a las del carrito (Carrito.js: recalcularItem / calcularTotales).
/// Es lógica pura: el servidor la usa para no depender de los precios que envía el navegador.
/// </summary>
public static class CalculadoraVenta
{
    public static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    public static LineaVentaCalculada Linea(int cantidad,
                                            decimal precioOriginal,
                                            decimal? precioConDescuento,
                                            decimal itbisPorcentaje)
    {
        // Un descuento nunca puede encarecer el producto
        var unitario = precioConDescuento.HasValue && precioConDescuento.Value < precioOriginal
            ? precioConDescuento.Value
            : precioOriginal;

        return new LineaVentaCalculada(
            PrecioOriginal: precioOriginal,
            PrecioUnitario: unitario,
            DescuentoLinea: Redondear((precioOriginal - unitario) * cantidad),
            Subtotal: Redondear(precioOriginal * cantidad),
            Itbis: itbisPorcentaje,
            MontoItbis: Redondear(unitario * cantidad * itbisPorcentaje / 100m));
    }

    public static TotalesVenta Totales(IEnumerable<LineaVentaCalculada> lineas, decimal descuentoGlobal)
    {
        var lista = lineas.ToList();
        var subtotal = lista.Sum(l => l.Subtotal);
        var descuentoProductos = lista.Sum(l => l.DescuentoLinea);
        var impuestos = lista.Sum(l => l.MontoItbis);

        // Igual que el carrito: el ITBIS se informa pero no se suma al total
        var total = subtotal - descuentoProductos - descuentoGlobal;

        return new TotalesVenta(subtotal, descuentoProductos, descuentoGlobal, impuestos, total);
    }
}
