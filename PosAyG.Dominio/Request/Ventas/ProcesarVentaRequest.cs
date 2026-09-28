namespace PosAyG.Dominio.Request.Ventas;

public class ProcesarVentaRequest
{
    public Guid? ClienteId { get; set; }
    public Guid? CotizacionId { get; set; }
    public List<ItemCarritoRequest> Items { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DescuentoGlobal { get; set; }
    public decimal Impuestos { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; }
    public decimal MontoEfectivo { get; set; }
    public decimal MontoTarjeta { get; set; }
    public decimal Itbis { get; set; }
    public decimal MontoItbis { get; set; }
    public string? NCF { get; set; }
}
