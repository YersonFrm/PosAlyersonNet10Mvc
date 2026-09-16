using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;

namespace PosAyG.Dominio.Entidades;

public class EntradasMercancias : ITieneSucursal
{
    public Guid Id { get; set; }
    public Guid ProveedorId { get; set; }
    public Guid UsuarioId { get; set; }
    public string NumeroFactura { get; set; } = null!;
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public EntradaMercanciaEstadoEnum Estado { get; set; }
    public string? Observaciones { get; set; }
    public DateTime CreadoEn { get; set; }
    public Guid SucursalId { get; set; }

    // Navegación
    public Proveedores? Proveedor { get; set; }
    public Usuarios? Usuario { get; set; }
    public ICollection<DetalleEntradaMercancia>? Detalles { get; set; }
    public Sucursales? Sucursal { get; set; }

}
