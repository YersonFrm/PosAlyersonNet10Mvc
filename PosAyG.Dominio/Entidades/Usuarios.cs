using Microsoft.AspNetCore.Identity;

namespace PosAyG.Dominio.Entidades;

public class Usuarios : IdentityUser<Guid>
{
    public string NombreCompleto { get; set; } = null!;
    public DateTime CreadoEn { get; set; } = DateTime.Now;

    // Navigation
    public ICollection<Caja>? Cajas { get; set; }
    public ICollection<Venta>? Ventas { get; set; }
    public ICollection<MovimientosInventarios>? MovimientosInventario { get; set; }
    public ICollection<Roles> Roles { get; set; }
}
