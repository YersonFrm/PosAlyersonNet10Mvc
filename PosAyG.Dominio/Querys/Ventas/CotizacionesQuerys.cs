namespace PosAyG.Dominio.Querys.Ventas;

public class CotizacionesQuerys
{
    public Guid Id { get; set; }
    public Guid VentaId { get; set; }
    public string Folio { get; set; }
    public string NombreCliente { get; set; }
    public string NombreVendedor { get; set; }
    public string NombreSucursal { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; }
    public bool TieneVenta { get; set; }
}
