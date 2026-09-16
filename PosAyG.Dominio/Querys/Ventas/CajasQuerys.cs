using PosAyG.Dominio.Enums;

namespace PosAyG.Dominio.Querys.Ventas;

public class CajasQuerys
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string NombreUsuario { get; set; } = null!;
    public string NombreSucursal { get; set; } = null!;
    public string FondoApertura { get; set; } = null!;
    public DateTime Apertura { get; set; }
    public DateTime Cierre { get; set; }
    public CajasEstadoEnum Estado { get; set; }
}
