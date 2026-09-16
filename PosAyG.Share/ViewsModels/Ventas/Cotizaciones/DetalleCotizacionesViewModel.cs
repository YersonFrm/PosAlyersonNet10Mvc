namespace PosAyG.Share.Ventas.Cotizaciones;

public class DetalleCotizacionesViewModel
{
    public Guid Id { get; set; }
    public Guid ProductoSucursalId { get; set; }
    public Guid ProductoId { get; set; }
    public string NombreProducto { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }
    public decimal SubTotal { get; set; }
}
