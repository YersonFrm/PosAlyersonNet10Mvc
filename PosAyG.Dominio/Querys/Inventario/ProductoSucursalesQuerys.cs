namespace PosAyG.Dominio.Querys.Inventario;

public class ProductoSucursalesQuerys
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public Guid SucursalId { get; set; }
    public string NombreProducto { get; set; }
    public string NombreProveedor { get; set; }
    public string NombreCategoria { get; set; }
    public string CodigoBarras { get; set; }
    public string NombreSucursal { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal Itbis { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool Estado { get; set; }
    public bool TieneDescuento { get; set; }
    public decimal? PrecioConDescuento { get; set; }
}
