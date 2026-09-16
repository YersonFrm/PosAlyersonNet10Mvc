namespace PosAyG.Share.ViewsModels.Inventario;

public class ProductoSucursalesViewModel 
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public Guid SucursalId { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioCompra { get; set; }
    public string NombreProducto { get; set; }
    public string NombreSucursal { get; set; }
    public string NombreCategoria { get; set; }
    public string NombreProveedor { get; set; }
    public string CodigoBarras { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public decimal Itbis { get; set; }
    public bool TieneDescuento { get; set; }
    public bool Estado { get; set; } = true;
}

