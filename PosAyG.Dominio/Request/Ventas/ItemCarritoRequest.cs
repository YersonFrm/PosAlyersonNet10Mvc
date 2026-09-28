namespace PosAyG.Dominio.Request.Ventas;

public class ItemCarritoRequest
{
    public Guid ProductoSucursalId { get; set; }
    public Guid ProductoId { get; set; } // ← mantener para el detalle
    public string? Nombre { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }

}
