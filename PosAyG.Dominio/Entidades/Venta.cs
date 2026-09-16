using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Venta : ITieneSucursal
{
    [Key]
    public Guid Id { get; set; }
    public string Folio { get; set; } = null!;
    public Guid CajaId { get; set; }
    public Guid CajeroId { get; set; } //USUARIOID
    public Guid? ClienteId { get; set; }
    public Guid SucursalId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Total { get; set; }
    public VentasMetodoPagoEnum MetodoPago { get; set; } //enums
    public VentasEstadoEnum Estado { get; set; } //enums
    public decimal MontoEfectivo { get; set; }
    public decimal MontoTarjeta { get; set; }
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
    public string? NCF { get; set; }


    // Navigation
    public Usuarios? Cajero { get; set; }
    public Clientes? Cliente { get; set; }
    public Caja? Caja { get; set; }
    public Sucursales? Sucursal { get; set; }
    public ICollection<DetallesVentas>? DetalleVentas { get; set; }
}

