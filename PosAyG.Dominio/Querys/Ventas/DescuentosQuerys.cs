namespace PosAyG.Dominio.Querys.Ventas;

public class DescuentosQuerys
{
    public Guid Id { get; set; }
    public Guid ProductoSucursalId { get; set; }
    public Guid SucursalId { get; set; }
    public string Producto { get; set; }
    public string Sucursal { get; set; }
    public decimal PrecioVenta { get; set; }
    public string Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal PrecioConDescuento { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public bool Estado { get; set; }
    public bool Expirado { get; set; }
}
