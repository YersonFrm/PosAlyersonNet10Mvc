using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas.Cotizaciones;

public class CotizacionesViewModel
{
    public Guid Id { get; set; }
    public string? Folio { get; set; }

    [Display(Name = "Cliente:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid ClienteId { get; set; }
    public string? NombreCliente { get; set; }

    [Display(Name = "Sucursal:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid SucursalId { get; set; }
    public string? NombreSucursal { get; set; }

    public string? NombreVendedor { get; set; }

    [Display(Name = "Condiciones de pago:")]
    [MaxLength(300, ErrorMessage = "Máximo 300 caracteres.")]
    public string? CondicionesPago { get; set; }

    [Display(Name = "Notas:")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Notas { get; set; }

    [Display(Name = "Vence el:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime FechaVencimiento { get; set; } = DateTime.Now.AddDays(15);

    public DateTime FechaEmision { get; set; } = DateTime.Now;
    public string Estado { get; set; } = "Pendiente";
    public Guid? VentaId { get; set; }
    public string? FolioVentaConvertida { get; set; }

    public decimal SubTotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }

    public List<DetalleCotizacionesViewModel> Detalles { get; set; } = new();

    // Listas para el formulario
    public IEnumerable<SelectListItem>? ListaClientes { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }
}
