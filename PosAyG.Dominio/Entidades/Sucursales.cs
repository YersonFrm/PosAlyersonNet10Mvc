namespace PosAyG.Dominio.Entidades;

public class Sucursales
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string RNC { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Email { get; set; }
    public string? Slogan { get; set; }
    public byte[]? Logo { get; set; }
    public bool CobrarItbis { get; set; }
    public decimal PorcentajeItbis { get; set; }
    public bool EsPrincipal { get; set; }
    public bool Estado { get; set; }
    public DateTime CreadoEn { get; set; }
    public DateTime ActualizadoEn { get; set; }
}
