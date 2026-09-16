namespace PosAyG.Dominio.Entidades;

public class DetalleEntradaMercancia
{
    public Guid Id { get; set; }
    public Guid EntradaId { get; set; }
    public Guid ProductoId { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }

    // Navegación
    public EntradasMercancias? Entrada { get; set; }
    public Productos? Producto { get; set; }
}
