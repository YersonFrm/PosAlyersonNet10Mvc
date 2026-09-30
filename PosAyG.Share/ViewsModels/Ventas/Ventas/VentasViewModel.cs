using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Querys.Ventas;

namespace PosAyG.Share.ViewsModels.Ventas.Ventas;

public class VentasViewModel
{
    public Guid Id { get; set; }
    public string Folio { get; set; } = null!;
    public Guid CajaId { get; set; }
    public Guid CajeroId { get; set; } //USUARIOID
    public Guid? ClienteId { get; set; }
    public Guid SucursalId { get; set; }
    public string? NombreCliente { get; set; }
    public string? NombreSucursal { get; set; }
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
    public ICollection<DetallesVentasQuerys>? DetalleVentas { get; set; }
}
