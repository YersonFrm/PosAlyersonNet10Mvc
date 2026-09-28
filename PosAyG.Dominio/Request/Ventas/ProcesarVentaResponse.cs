namespace PosAyG.Dominio.Request.Ventas;

public class ProcesarVentaResponse
{
    public Guid Id { get; set; }
    public bool Exito { get; set; }
    public string Mensaje { get; set; }
    public string Folio { get; set; }
    public decimal Cambio { get; set; }
}
