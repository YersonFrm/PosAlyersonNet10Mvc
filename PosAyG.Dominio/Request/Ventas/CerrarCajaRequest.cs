namespace PosAyG.Dominio.Request.Ventas;

public class CerrarCajaRequest
{
    public decimal EfectivoContado { get; set; }
    public string? Observaciones { get; set; }
}
