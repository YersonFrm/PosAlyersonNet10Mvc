using PosAyG.Dominio.Interfaz;

namespace PosAyG.Dominio.Entidades;

public class ProductoSucursales : ITieneSucursal
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public Guid SucursalId { get; set; }
    public int StockActual { get; set; }
    public int StockMinimo { get; set; }
    public bool Estado { get; set; }

    // Navegación
    public Productos? Producto { get; set; }
    public Sucursales? Sucursal { get; set; }
    public ICollection<Descuentos>? Descuentos { get; set; }
}
