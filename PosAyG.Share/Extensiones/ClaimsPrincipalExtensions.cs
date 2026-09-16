using System.Security.Claims;

namespace PosAyG.Share.Extensiones;

public static class ClaimsPrincipalExtensions
{
    public static string GetUserId(this ClaimsPrincipal principal)
    {
        if (principal == null)
        {
            throw new ArgumentException(nameof(principal));
        }

        var claim = principal.FindFirst(ClaimTypes.NameIdentifier);


        return claim?.Value;
    }
    public static string GetUserEmail(this ClaimsPrincipal principal)
    {
        if (principal == null)
        {
            throw new ArgumentException(nameof(principal));
        }

        var claim = principal.FindFirst(ClaimTypes.Email);

        return claim?.Value;
    }
    public static Guid GetCajaId(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var claim = principal.FindFirst("CajaId");

        if (claim == null || string.IsNullOrEmpty(claim.Value))
            return Guid.Empty;

        return Guid.TryParse(claim.Value, out var result) ? result : Guid.Empty;
    }
    public static Guid SucursalId(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var claim = principal.FindFirst("SucursalId");

        if (claim == null || string.IsNullOrEmpty(claim.Value))
            return Guid.Empty;

        return Guid.TryParse(claim.Value, out var result) ? result : Guid.Empty;
    }
    public static string GetNombreCompleto(this ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var claim = principal.FindFirst("NombreCompleto");

        return claim?.Value;
    }

}
