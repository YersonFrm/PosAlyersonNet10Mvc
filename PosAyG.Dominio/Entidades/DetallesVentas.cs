
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class DetallesVentas
{
    [Key]
    public Guid Id { get; set; }
    public Guid VentaId { get; set; }
    public Guid ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoLinea { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }
    public decimal SubTotal { get; set; }


    // Navigation
    public Venta? Venta { get; set; }
    public Productos? Producto { get; set; }

}
