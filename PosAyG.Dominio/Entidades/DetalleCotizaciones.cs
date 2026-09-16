namespace PosAyG.Dominio.Entidades;

public class DetalleCotizaciones
{
    public Guid Id { get; set; }
    public Guid CotizacionId { get; set; }
    public Guid ProductoSucursalId { get; set; }
    public Guid ProductoId { get; set; }
    public string NombreProducto { get; set; } // ← snapshot, por si el producto cambia después
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }
    public decimal SubTotal { get; set; }

    public Cotizaciones Cotizacion { get; set; }
    public ProductoSucursales ProductoSucursal { get; set; }
}
