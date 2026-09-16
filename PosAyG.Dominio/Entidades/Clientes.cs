using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Clientes
{
    [Key]
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Email { get; set; }
    public string RncCedula { get; set; } = null!;
    public decimal LimiteCredito { get; set; }
    public decimal SaldoDeuda { get; set; }
    public int Puntos { get; set; }
    public DateTime CreadoEn { get; set; }
    public bool Estado { get; set; }

    // Navigation
    public ICollection<Venta>? Ventas { get; set; }
}
