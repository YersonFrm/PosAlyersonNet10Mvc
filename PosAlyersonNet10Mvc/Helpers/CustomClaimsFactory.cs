using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PorAyG.Data.Data;
using PosAyG.Dominio.Entidades;
using System.Security.Claims;

namespace PosAlyersonNet10Mvc.Helpers;
public class CustomClaimsFactory : UserClaimsPrincipalFactory<Usuarios, Roles>
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<Usuarios> _userManager;
    private readonly RoleManager<Roles> _roleManager;

    public CustomClaimsFactory(UserManager<Usuarios> userManager,
                               RoleManager<Roles> roleManager,
                               ApplicationDbContext context,
                               IOptions<IdentityOptions> options) : base(userManager, roleManager, options)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Usuarios user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        //Agregar nombre completo
        identity.AddClaim(new Claim("NombreCompleto", user.NombreCompleto));

        // Validar si es cajero
        var caja = await _context.Cajas
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.UsuarioId == user.Id);

        if (caja != null)
        {
            identity.AddClaim(new Claim("CajaId", caja.Id.ToString()));
        } 

        return identity;
    }

}

