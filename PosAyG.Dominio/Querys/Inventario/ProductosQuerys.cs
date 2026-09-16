namespace PosAyG.Dominio.Querys.Inventario;

public class ProductosQuerys
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public string NombreCategoria { get; set; }
    public string NombreSucursal { get; set; }
    public string NombreProveedor { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal PrecioVenta { get; set; }
    public int StockActual { get; set; }
    public bool Estado { get; set; }
}
