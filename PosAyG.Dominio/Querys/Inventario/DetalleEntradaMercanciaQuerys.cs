namespace PosAyG.Dominio.Querys.Inventario;

public class DetalleEntradaMercanciaQuerys
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string Producto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
