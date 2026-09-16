namespace PosAyG.Share.ViewsModels.Inventario;

public class DetalleEntradaMercanciaViewModel
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string? NombreProducto { get; set; }
    public Guid EntradaId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
