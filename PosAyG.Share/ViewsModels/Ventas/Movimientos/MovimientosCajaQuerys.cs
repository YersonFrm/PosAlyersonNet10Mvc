namespace PosAyG.Share.Ventas.Movimientos;

public class MovimientosCajaQuerys
{
    public Guid Id { get; set; }
    public Guid CajaId { get; set; }
    public Guid SucursalId { get; set; }
    public string NombreCaja { get; set; }
    public string NombreUsuario { get; set; }
    public string NombreSucursal { get; set; }
    public string Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Concepto { get; set; }
    public DateTime Fecha { get; set; }
}
