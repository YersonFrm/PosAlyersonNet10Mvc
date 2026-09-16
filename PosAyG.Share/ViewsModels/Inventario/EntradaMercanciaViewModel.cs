using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Inventario;

public class EntradaMercanciaViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "N° Factura")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string NumeroFactura { get; set; } = null!;

    public string? NombreUsuario { get; set; }
    public string? NombreProveedor { get; set; }


    [Display(Name = "Proveedor")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid ProveedorId { get; set; }

    public Guid UsuarioId { get; set; }


    [Display(Name = "Sucursales")]
    public Guid SucursalId { get; set; }

    [Display(Name = "Fecha")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime Fecha { get; set; }

    [Display(Name = "Total")]
    public decimal Total { get; set; }

    [Display(Name = "Estado")]
    public string Estado { get; set; }

    [Display(Name = "Observaciones")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Observaciones { get; set; }

    public IEnumerable<SelectListItem>? ListaProveedores { get; set; }
    public IEnumerable<SelectListItem>? ListaProductos { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }
    public ICollection<DetalleEntradaMercanciaViewModel>? Detalles { get; set; }
    public bool MostrarSucursales { get; set; } = false;
}

