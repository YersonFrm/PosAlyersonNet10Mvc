using PosAyG.Dominio.Enums;

namespace PosAyG.Share.Ventas.Ventas;

public class ProductosVentasViewModel
{
    public Guid Id { get; set; } //ESTE NO FUNCIONA
    public Guid ProductoSucursalId { get; set; }
    public Guid ProductoId { get; set; }
    public string? Nombre { get; set; }
    public string? CodigoBarras { get; set; }
    public int StockActual { get; set; }
    public ProductosUnidadMedidaEnum? UnidadMedida { get; set; }
    public string? NombreCategoria { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioOriginal { get; set; }
    public bool TieneDescuento { get; set; }
    public decimal? PorcentajeDescuento { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }

}
