namespace PosAyG.Share.Ventas.Ventas;

public class ResumenVentasViewModel
{
    public decimal TotalVentas { get; set; }
    public int CantidadVentas { get; set; }
    public decimal TotalDescuentos { get; set; }
    public int VentasAnuladas { get; set; }
}