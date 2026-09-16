namespace PosAyG.Share.Ventas.Ventas;

public class CerrarCajaResponse
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
}
