using PosAyG.Share.Helpers;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Inventario;

public class EntradaMercanciaViewModel
{
    public Guid Id { get; set; }

    [DisplayName("N° Factura:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string NumeroFactura { get; set; } = null!;

    public string? NombreUsuario { get; set; }
    public string? NombreProveedor { get; set; }
    public string? NombreSucursal { get; set; }

    [DisplayName("Proveedor:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid ProveedorId { get; set; }

    public Guid UsuarioId { get; set; }


    [DisplayName("Sucursales")]
    public Guid SucursalId { get; set; }

    [Display(Name = "Fecha:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public DateTime Fecha { get; set; }

    [DisplayName("Total:")]
    public decimal Total { get; set; }

    [DisplayName("Estado:")]
    public string Estado { get; set; } = string.Empty;

    [DisplayName("Observaciones:")]
    [MaxLength(500, ErrorMessage = "Máximo 500 caracteres.")]
    public string? Observaciones { get; set; }

    public IEnumerable<SelectListItem>? ListaProveedores { get; set; }
    public IEnumerable<SelectListItem>? ListaProductos { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }
    public ICollection<DetalleEntradaMercanciaViewModel>? Detalles { get; set; }
    public bool MostrarSucursales { get; set; } = false;
}

