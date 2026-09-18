using FluentValidation.Results;
using PosAyG.Dominio.Entidades;
using System.Security.Claims;

namespace PosAyG.Dominio.Interfaz;

public interface IUsuarioRepositorio
{
    Task<ValidationResult> AddAsync(Usuarios entidad,
                                    string password,
                                    Guid rolId,
                                    List<Guid> SucursalesAsignadas,
                                    List<string> PermisosEspeciales);
    Task<ValidationResult> BloquearUsuario(Usuarios entidad);
    Task<ValidationResult> CambiarClave(Usuarios entidad, string viejaClave, string nuevaClave);
    Task<ValidationResult> CerrarSession();
    Task<Usuarios?> GetByIdAsync(Guid id);
    Task<IList<Claim>?> GetClaimsUserAsync(Guid usuarioId);
    Task<IQueryable<Usuarios>> GetQueryable();
    Task<IList<string>> GetRolByUsuario(Usuarios entidad);
    Task<ValidationResult> LoginAsync(string username, string password, bool recordar);
    Task<ValidationResult> ResetearClave(Usuarios entidad, string nuevaClave = "");
    Task<ValidationResult> UpdateAsync(Usuarios entidad,
                                       Guid rolId,
                                       List<Guid> SucursalesAsignadas,
                                       List<string> PermisosEspeciales);
    Task<ValidationResult> UpdateMyProfileAsync(Usuarios entidad, string password);
}
