using PosAyG.Dominio.Enums;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Productos
{
    [Key]
    public Guid Id { get; set; }
    public string CodigoBarras { get; set; } = null!;
    public byte[] CodigoBarrasImagen { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public Guid CategoriaId { get; set; }
    public Guid ProveedorId { get; set; }
    public decimal PrecioCompra { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal Itbis { get; set; }
    public ProductosUnidadMedidaEnum? UnidadMedida { get; set; }
    public bool Estado { get; set; }
    public string? Descripcion { get; set; }


    //navegacion
    public Proveedores? Proveedor { get; set; }
    public Categorias? Categoria { get; set; }
    public ICollection<DetallesVentas>? DetalleVentas { get; set; }
    public ICollection<MovimientosInventarios>? MovimientosInventario { get; set; }
    public ICollection<ProductoSucursales>? ProductoSucursales { get; set; }
    public ICollection<ProductoImagenes> Imagenes { get; set; } 


}
