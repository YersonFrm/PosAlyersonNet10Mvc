using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;

namespace PosAyG.Dominio.Entidades;

public class Cotizaciones : ITieneSucursal
{
    public Guid Id { get; set; }
    public string Folio { get; set; }
    public Guid ClienteId { get; set; }
    public Guid VendedorId { get; set; } // usuario que la creó
    public Guid SucursalId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public string? CondicionesPago { get; set; }
    public string? Notas { get; set; }
    public DateTime FechaEmision { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public CotizacionesEstadoEnum Estado { get; set; }
    public Guid? VentaId { get; set; } // ← se llena al convertir

    // Navegación
    public Clientes Cliente { get; set; }
    public Usuarios Vendedor { get; set; }
    public Sucursales Sucursal { get; set; }
    public Venta? Venta { get; set; }
    public ICollection<DetalleCotizaciones> Detalles { get; set; }
}
