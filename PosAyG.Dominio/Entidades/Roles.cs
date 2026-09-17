using Microsoft.AspNetCore.Identity;

namespace PosAyG.Dominio.Entidades;

public class Roles : IdentityRole<Guid>
{
    public bool Estado { get; set; }

    // Navigation
    public ICollection<Usuarios>? Usuarios { get; set; }
}
