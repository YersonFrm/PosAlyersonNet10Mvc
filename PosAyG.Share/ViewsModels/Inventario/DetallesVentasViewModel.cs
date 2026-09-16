namespace PosAyG.Share.ViewsModels.Inventario;

public class DetallesVentasViewModel
{
    public Guid Id { get; set; }
    public Guid VentaId { get; set; }
    public Guid ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public decimal SubTotal { get; set; }
}
