using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas;

public class AbrirCajaViewModel
{
    public Guid CajaId { get; set; }
    public string NombreCaja { get; set; }

    [Required(ErrorMessage = "El fondo de apertura es requerido.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El fondo debe ser mayor a cero.")]
    public decimal FondoApertura { get; set; }
}

