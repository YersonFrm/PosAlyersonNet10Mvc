namespace PosAyG.Dominio.Querys.Ventas;

public class VentasQuerys
{
    public Guid Id { get; set; }
    public Guid CajaId { get; set; }
    public string Folio { get; set; }
    public string NombreCaja { get; set; }
    public string NombreUsuario { get; set; }
    public string? NombreCliente { get; set; }
    public string? NombreSucursal { get; set; }
    public int Cantidad { get; set; }
    public string? RncCedulaCliente { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; }
    public string Estado { get; set; }
    public decimal MontoEfectivo { get; set; }
    public decimal MontoTarjeta { get; set; }
    public decimal Cambio { get; set; }
    public DateTime Fecha { get; set; }
    public string? NCF { get; set; }
    public Guid SucursalId { get; set; }

    public ICollection<DetallesVentasQuerys>? DetalleVentas { get; set; }
}
