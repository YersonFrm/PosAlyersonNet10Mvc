using PosAyG.Dominio.Enums;
using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas.Ventas;

public class DescuentosViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Producto")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid ProductoSucursalId { get; set; }

    [Display(Name = "Tipo de descuento")]
    [Required(ErrorMessage = "*Obligatorio")]
    public TipoDescuentoEnum Tipo { get; set; }

    [Display(Name = "Valor")]
    [Required(ErrorMessage = "*Obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    public decimal Valor { get; set; }

    [Display(Name = "Precio con descuento")]
    public decimal PrecioConDescuento { get; set; }

    [Display(Name = "Fecha de expiración")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime FechaExpiracion { get; set; }

    [Display(Name = "Estado")]
    public bool Estado { get; set; }

    // Solo lectura
    public string? NombreProducto { get; set; }
    public decimal? PrecioVenta { get; set; }

    [Required(ErrorMessage = "*Obligatorio")]
    public List<Guid> SucursalesSeleccionadas { get; set; } = new();
    public IEnumerable<SelectListItem>? ListaProductos { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }

}
