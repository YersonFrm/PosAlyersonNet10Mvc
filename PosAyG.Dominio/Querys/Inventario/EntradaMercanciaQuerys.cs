namespace PosAyG.Dominio.Querys.Inventario;

public class EntradaMercanciaQuerys
{
    public Guid Id { get; set; }
    public Guid SucursalId { get; set; }
    public string NumeroFactura { get; set; }
    public string Proveedor { get; set; }
    public string Usuario { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; }
    public string NombreSucursal { get; set; }
    public string? Observaciones { get; set; }

    public ICollection<DetalleEntradaMercanciaQuerys> Detalles { get; set; }
}
