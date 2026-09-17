using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;
using PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Models._4.__ViewsModels;

namespace PosAyG.Aplicacion.Interfaz;

public interface IUsuariosApp
{
    Task<ValidationResult> AddAsync(CrearUsuarioViewModel model);
    Task<ValidationResult> BloquearUsuario(Guid usuarioId);
    Task<ValidationResult> CambiarClave(Guid usuarioId, string viejaClave, string nuevaClave);
    Task<ValidationResult> CerrarSession();
    Task<IEnumerable<UsuariosViewModel>> GetAllAsync();
    Task<DtResult<UsuarioQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<EditarUsuarioViewModel?> GetById(Guid Id);
    Task<List<string>> GetClaimsEspeciales(Guid Id);
    Task<MiPerfilViewModel?> GetMyProfileById();
    Task<List<Guid>> GetSucursalesAsignadas(Guid Id);
    Task<ValidationResult> Login(string username, string password, bool recordar);
    Task<ValidationResult> ResetearClave(Guid usuarioId, string nuevaClave = "");
    Task<ValidationResult> UpdateAsync(EditarUsuarioViewModel model);
    Task<ValidationResult> UpdateMyProfileAsync(MiPerfilViewModel model);
}
