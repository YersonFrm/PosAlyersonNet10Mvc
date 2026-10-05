namespace PosAyG.Dominio.Request.Ventas;

public class CerrarCajaRequest
{
    public Guid? CajaId { get; set; }
    public decimal EfectivoContado { get; set; }
    public string? Observaciones { get; set; }
    public string? MotivoCierre { get; set; }
}
