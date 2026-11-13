using PosAyG.Dominio.Enums;
using PosAyG.Share.Helpers;
using PosAyG.Share.ViewsModels.Admin;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Inventario;

public class ProductosViewModel
{
    public Guid Id { get; set; }
    public string CodigoBarras { get; set; }
    public byte[] CodigoBarrasImagen { get; set; }

    [Display(Name = "Nombre:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public string Nombre { get; set; }

    [Display(Name = "Categorias:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid? CategoriaId { get; set; }
    public Guid? CategoriaPadreId { get; set; }

    //public Guid? SucursalId { get; set; }
    public string? NombreCategoria { get; set; }

    [Display(Name = "Proveedores:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public Guid? ProveedorId { get; set; }
    public string? NombreProveedor { get; set; }

    [Display(Name = "P. Compra:")]
    //[Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0")]
    [Required(ErrorMessage = "*Obligatorio")]
    public decimal PrecioCompra { get; set; }

    [Display(Name = "P. Venta:")]
    //[Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0")]
    [Required(ErrorMessage = "*Obligatorio")]
    public decimal PrecioVenta { get; set; }

    //[Display(Name = "Cant. Venta:")]
    //public int StockVenta { get; set; } = 0;

    //[Display(Name = "Cant. Actual:")]
    //[Required(ErrorMessage = "*Obligatorio")]
    //[Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 1")]
    //public int StockActual { get; set; }

    //[Display(Name = "Cant. Minima:")]
    //[Required(ErrorMessage = "*Obligatorio")]
    //public int StockMinimo { get; set; }

    [Display(Name = "ITBIS (%):")]
    [Range(0, 100, ErrorMessage = "Debe estar entre 0 y 100.")]
    public decimal Itbis { get; set; }

    [Display(Name = "Unidad medida:")]
    [Required(ErrorMessage = "*Obligatorio")]
    public ProductosUnidadMedidaEnum? UnidadMedida { get; set; }

    [Display(Name = "Estado:")]
    public bool Estado { get; set; } = true;

    [Display(Name = "Descripción:")]
    public string? Descripcion { get; set; }
    public Guid? ImagenPrincipalId { get; set; }      // elegida entre las ya guardadas
    public int? ImagenPrincipalIndice { get; set; }  // o posición dentro de ImagenesNuevas

    public List<ProductoImagenViewModel> Imagenes { get; set; } = new();
    public IEnumerable<SelectListItem>? ListaCategorias { get; set; }
    public string? CategoriaNombre { get; set; }
    public IEnumerable<SelectListItem>? ListaProveedores { get; set; }
    public string? ProveedorNombre { get; set; }
    public IEnumerable<SelectListItem>? ListaUnidadMedida { get; set; }
    public List<SucursalesViewModel>? ListaSucursales { get; set; }
    public List<ProductoSucursalesViewModel>? SucursalesProducto { get; set; }

    
    
}

