using PosAyG.Dominio.Enums;
using PosAyG.Share.Helpers;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas.Ventas;

public class DescuentosViewModel
{
    public Guid Id { get; set; }

    [DisplayName("Producto:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid ProductoSucursalId { get; set; }

    [DisplayName("Tipo de descuento:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public string Tipo { get; set; }


    [DisplayName("Valor:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
    public decimal Valor { get; set; }

    [DisplayName("Precio con descuento:")]
    public decimal PrecioConDescuento { get; set; }

    [DisplayName("Fecha de expiración:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime FechaExpiracion { get; set; }

    [DisplayName("Estado:")]
    public bool Estado { get; set; }

    // Solo lectura
    public string? NombreProducto { get; set; }
    public decimal? PrecioVenta { get; set; }
    public DateTime CreadoEn { get; set; }

    [Required(ErrorMessage = "*Obligatorio")]
    [DisplayName("Sucursales:")]
    public List<Guid> SucursalesSeleccionadas { get; set; } = new();
    public IEnumerable<SelectListItem>? ListaProductos { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }

}
