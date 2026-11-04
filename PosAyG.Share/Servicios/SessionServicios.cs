using Microsoft.AspNetCore.Http;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Extensiones;
using System.Text;

namespace PosAyG.Share.Servicios;

public class SessionServicios : ISessionServicios
{
    private readonly IHttpContextAccessor _accessor;

    public SessionServicios(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public bool IsAutenticated()
        => _accessor.HttpContext.User.Identity.IsAuthenticated;

    public string NombreUsuario
        => _accessor.HttpContext.User.Identity.Name;

    public string NombreCompleto
        => IsAutenticated() ? _accessor.HttpContext.User.GetNombreCompleto() : string.Empty;

    public string NombreSucursal
        => IsAutenticated() ? _accessor.HttpContext?.Session.GetString("NombreSucursal") ?? "SIN SUCURSAL" : string.Empty;

    public bool IsSuperAdmin
        => _accessor.HttpContext?.User.HasClaim(
            c => c.Type == "superadministrador" && 
            c.Value == "super_admin_control_total") ?? false;

    public bool IsVendedor
        => ObtenerClaimsSession<bool>("IsVendedor");

    public bool PuedeGestionarSucursales =>
        IsAutenticated() && (IsSuperAdmin ||
         (TienePermisoEspecial("gestionar_sucursales_asignadas")
          && ObtenerSucursalesIdAsignadas().Count > 1));

    public bool TieneSucursalActiva 
        => ObtenerClaimsSession<Guid>("SucursalActiva") != Guid.Empty;

    public bool SinSucursalesAsignadas =>
        IsAutenticated() && ObtenerSucursalesIdAsignadas().Count == 0;

    public bool RequiereElegirSucursal =>
       IsAutenticated() && !TieneSucursalActiva && ObtenerSucursalesIdAsignadas().Count > 1;

    public Guid ObtenerUserId()
        => IsAutenticated() ? Guid.Parse(_accessor.HttpContext.User.GetUserId()) : Guid.Empty;

    public Guid ObtenerCajaId()
        => IsAutenticated() ? _accessor.HttpContext.User.GetCajaId() : Guid.Empty;

    public Guid ObtenerSucursalId()
    {
        if (!IsAutenticated()) return Guid.Empty;

        // buscamos todas las sucursales asignadas
        var sucursalesAsignadas = ObtenerSucursalesIdAsignadas();

        // si el usuario tiene un sucursal le retorname la misma
        if (sucursalesAsignadas.Count == 1) return sucursalesAsignadas[0];

        // si el usuario tiene mas de 2 (ya prveio elegio una sucursal)
        var sucursalactiva = ObtenerClaimsSession<Guid>("SucursalActiva");

        if (sucursalactiva == Guid.Empty) return Guid.Empty;

        return sucursalactiva;
    }

    public bool TienePermisoEspecial(string permiso)
        => _accessor.HttpContext?.User.HasClaim(c => c.Type == "PermisoEspecial" && c.Value == permiso) ?? false;

    public List<Guid> ObtenerSucursalesIdAsignadas()
    {
        return _accessor.HttpContext?.User
                .FindAll("SucursalId")
                .Select(c => Guid.Parse(c.Value))
                .ToList() ?? new();
    }

    public void AgregarClaimsSession<T>(string nameSession, T valorSession)
    {
        if (IsAutenticated())
        {
            var json = System.Text.Json.JsonSerializer.Serialize(valorSession);
            _accessor.HttpContext?.Session.SetString(nameSession, json);
        }
    }

    public T ObtenerClaimsSession<T>(string nombreValor)
    {
        if (IsAutenticated())
        {
            var json = _accessor.HttpContext?.Session.GetString(nombreValor);

            if (string.IsNullOrEmpty(json))
            {
                // Si T es List<string>, devolvemos una lista vacía
                if (typeof(T) == typeof(List<string>))
                {
                    return (T)(object)new List<string>();
                }

                return default!;
            }

            var jsonSerialziado = System.Text.Json.JsonSerializer.Deserialize<T>(json)!;

            if (typeof(T) == typeof(List<string>))
            {
                // Convertimos el objeto a List<string>
                var listaSerializada = (List<string>)(object)jsonSerialziado;

                if (!listaSerializada.Any() && nombreValor == "NombreSucursal")
                {
                    listaSerializada.Add("SIN SUCURSAL");
                }

                return (T)(object)listaSerializada;
            }

            return jsonSerialziado;
        }

        return default!;
    }

    public bool PuedeAccederASucursal(Guid sucursalId)
    {
        if (!IsAutenticated() || sucursalId == Guid.Empty) return false;

        // SuperAdmin: todas. Que exista y esté activa lo valida ActivarAsync; al guardar, la FK.
        if (IsSuperAdmin) return true;

        if (!ObtenerSucursalesIdAsignadas().Contains(sucursalId)) return false;

        // Con permiso: cualquiera de sus asignadas. Sin permiso: solo la activa.
        return PuedeGestionarSucursales || sucursalId == ObtenerSucursalId();
    }

    public void BorrarSession()
        => _accessor.HttpContext?.Session.Clear();

}

