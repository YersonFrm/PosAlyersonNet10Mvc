namespace PosAyG.Dominio.Querys.Ventas;

public class DetallesVentasQuerys
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public decimal Itbis { get; set; }       // ← porcentaje
    public decimal MontoItbis { get; set; }  // ← monto calculado
    public decimal Subtotal { get; set; }
}
