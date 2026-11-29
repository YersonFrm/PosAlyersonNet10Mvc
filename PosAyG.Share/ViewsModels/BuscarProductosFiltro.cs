using PosAyG.Dominio.Enums;

namespace PosAyG.Share.ViewsModels;

public record BuscarProductosFiltro(string? Param, Guid? CategoriaId, Guid? SucursalId, bool SoloConStock);

public class ProductoBuscadoQuery
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? CodigoBarras { get; set; }
    public int StockActual { get; set; }
    public decimal Itbis { get; set; }
    public decimal PrecioOriginal { get; set; }
    public decimal PrecioCompra { get; set; }
    public string? ImagenPrincipal { get; set; }
    public decimal? DescuentoPrecio { get; set; }
    public TipoDescuentoEnum? DescuentoTipo { get; set; }
    public decimal? DescuentoValor { get; set; }
}

public class ProductoBuscadoViewModel
{
    public Guid Id { get; set; }                  // ProductoSucursalId
    public Guid ProductoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? CodigoBarras { get; set; }
    public int StockActual { get; set; }
    public decimal Itbis { get; set; }
    public decimal PrecioVenta { get; set; }      // ya con descuento
    public decimal PrecioOriginal { get; set; }
    public bool TieneDescuento { get; set; }
    public decimal? PorcentajeDescuento { get; set; }
    public decimal? PrecioCompra { get; set; }    // solo en BuscarProductosCompra
    public string? ImagenPrincipal { get; set; }  // RutaRelativa
}