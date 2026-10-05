namespace PosAyG.Dominio.Entidades;

public class CortesCajas
{
    public Guid Id { get; set; }
    public Guid CajaId { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid? CerradoPorUsuarioId { get; set; } 
    public decimal FondoApertura { get; set; }
    public decimal TotalVentas { get; set; }
    public decimal TotalEntradas { get; set; }
    public decimal TotalSalidas { get; set; }
    public decimal EfectivoEsperado { get; set; }
    public decimal EfectivoContado { get; set; }
    public decimal Diferencia { get; set; }
    public DateTime Fecha { get; set; }
    public string? MotivoCierreAjeno { get; set; }
    public string? Observaciones { get; set; }

    // Navigation
    public Caja? Caja { get; set; }
    public Usuarios? CerradoPorUsuario { get; set; }
    public Usuarios? Usuario { get; set; }
}
