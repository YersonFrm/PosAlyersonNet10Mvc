namespace PosAyG.Dominio.Querys.Admin;

public class SucursalesQuerys
{
    public Guid Id { get; set; }
    public string Nombre { get; set; }
    public string RNC { get; set; }
    public string Direccion { get; set; }
    public string Telefono { get; set; }
    public string? Email { get; set; }
    public bool CobrarItbis { get; set; }
    public decimal PorcentajeItbis { get; set; }
    public bool EsPrincipal { get; set; }
    public bool Estado { get; set; }
    public byte[]? Logo { get; set; }
}
