using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels;

public class ClientesViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "*Obligatorio.")]
    [Display(Name = "Nombre :")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "*Obligatorio.")]
    [Display(Name = "Telefono :")]
    public string Telefono { get; set; }

    [Display(Name = "Email :")]
    [EmailAddress(ErrorMessage = "Email no válido")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "*Obligatorio.")]
    [Display(Name = "Cedula :")]
    public string RncCedula { get; set; }

    [Display(Name = "Limite credito :")]
    public decimal LimiteCredito { get; set; }

    [Display(Name = "Saldo :")]
    public decimal SaldoDeuda { get; set; } = 0;

    [Display(Name = "Puntos :")]
    public int Puntos { get; set; } = 0;
    public DateTime CreadoEn { get; set; } = DateTime.Today;
    public bool Estado { get; set; } = true;
    public decimal CreditoDisponible => LimiteCredito - SaldoDeuda;
}
