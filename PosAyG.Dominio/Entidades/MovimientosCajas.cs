using PosAyG.Dominio.Enums;

namespace PosAyG.Dominio.Entidades;

public class MovimientosCajas
{
    public Guid Id { get; set; }
    public Guid CajaId { get; set; }
    public Guid UsuarioId { get; set; }
    public MovimientoCajaTipoEnum Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Concepto { get; set; }
    public DateTime Fecha { get; set; }

    // Navigation
    public Caja Caja { get; set; }
    public Usuarios Usuario { get; set; }
}
