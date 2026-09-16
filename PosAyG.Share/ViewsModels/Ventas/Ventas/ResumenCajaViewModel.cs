namespace PosAyG.Share.Ventas.Ventas;

public class ResumenCajaViewModel
{
    public Guid CajaId { get; set; }
    public string NombreCaja { get; set; }
    public string Cajero { get; set; }
    public DateTime Apertura { get; set; }
    public decimal FondoApertura { get; set; }

    // Ventas por método de pago
    public decimal TotalEfectivo { get; set; }
    public decimal TotalTarjeta { get; set; }
    public decimal TotalTransferencia { get; set; }
    public decimal TotalCredito { get; set; }
    public decimal TotalMixto { get; set; }

    // Movimientos de caja
    public decimal TotalEntradas { get; set; }
    public decimal TotalSalidas { get; set; }

    // Totales calculados
    public decimal TotalVentas { get; set; }
    public decimal EfectivoEsperado { get; set; }
}
