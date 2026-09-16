namespace PosAyG.Share.Ventas.Movimientos;

public class RegistrarMovimientoRequest
{
    public string Tipo { get; set; }      // "Entrada" | "Salida"
    public decimal Monto { get; set; }
    public string Concepto { get; set; }
}
