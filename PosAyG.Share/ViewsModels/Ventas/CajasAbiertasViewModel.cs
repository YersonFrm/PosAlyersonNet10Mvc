namespace PosAyG.Share.Ventas;

public class CajasAbiertasViewModel
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } 
    public string NombreCajero { get; set; }
    public string NombreSucursal { get; set; }
    public decimal FondoApertura { get; set; }
    public DateTime Apertura { get; set; }
}
