using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PosAlyersonNet10Mvc.Helpers;

public class RequierePermisoAttribute(params string[] permisos) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext ctx)
    {
        var u = ctx.HttpContext.User;
        var esSuper = u.HasClaim(c => c.Type == "superadministrador" && c.Value == "super_admin_control_total");

        if (esSuper || permisos.Any(p => u.HasClaim(c => c.Value.Equals(p, StringComparison.OrdinalIgnoreCase))))
            return;

        ctx.Result = new JsonResult(new { exito = false, codigo = 403, mensaje = "No tienes permisos para esta consulta." })
        { StatusCode = 403 };
    }
}
