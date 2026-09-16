using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;


namespace PosAyG.Dominio.Entidades;

public class Caja : ITieneSucursal
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public Guid? UsuarioId { get; set; }   // ← cajero asignado actualmente
    public Guid SucursalId { get; set; }
    public decimal FondoApertura { get; set; }
    public CajasEstadoEnum Estado { get; set; }
    public DateTime? Apertura { get; set; }
    public DateTime? Cierre { get; set; }


    // Navigation
    public Usuarios? Usuario { get; set; }
    public ICollection<Venta>? Ventas { get; set; }
    public ICollection<MovimientosCajas>? MovimientosCaja { get; set; }
    public ICollection<CortesCajas> CortesCaja { get; set; }
    public Sucursales? Sucursal { get; set; }
}
