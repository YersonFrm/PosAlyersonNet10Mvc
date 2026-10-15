namespace PosAyG.Dominio.Interfaz;

public interface ISessionServicios
{
    string NombreUsuario { get; }
    string NombreCompleto { get; }
    string NombreSucursal { get; }
    bool IsSuperAdmin { get; }
    bool IsVendedor { get; }
    bool PuedeGestionarSucursales { get; }
    bool TieneSucursalActiva { get; }
    bool SinSucursalesAsignadas { get; }
    bool RequiereElegirSucursal { get; }

    void AgregarClaimsSession<T>(string nameSession, T valorSession);
    void BorrarSession();
    bool IsAutenticated();
    Guid ObtenerCajaId();
    T ObtenerClaimsSession<T>(string nombreValor);
    List<Guid> ObtenerSucursalesIdAsignadas();
    Guid ObtenerSucursalId();
    Guid ObtenerUserId();
    bool PuedeAccederASucursal(Guid sucursalId);
    bool TienePermisoEspecial(string permiso);
}
