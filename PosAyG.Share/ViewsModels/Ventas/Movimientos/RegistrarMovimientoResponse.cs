namespace PosAyG.Share.Ventas.Movimientos;

public class RegistrarMovimientoResponse
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; }
    public string Tipo { get; set; }
    public decimal Monto { get; set; }
}
