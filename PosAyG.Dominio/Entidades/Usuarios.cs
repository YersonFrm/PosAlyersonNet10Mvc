using Microsoft.AspNetCore.Identity;

namespace PosAyG.Dominio.Entidades;

public class Usuarios : IdentityUser<Guid>
{
    public string NombreCompleto { get; set; } = null!;
}
