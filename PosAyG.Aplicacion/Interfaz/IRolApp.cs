using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;

namespace PosAyG.Aplicacion.Interfaz;

public interface IRolApp
{
    Task<ValidationResult> AddAsync(RolesViewModel model);
    Task<ValidationResult> DesactivateAsync(Guid Id);
    Task<IEnumerable<RolesViewModel>> GetAllAsync();
    Task<DtResult<RolesQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<RolesViewModel?> GetById(Guid Id);
    Task<IEnumerable<RolesClaimsViewModel>> GetRolesClaims(Guid rolId);
    Task<ValidationResult> UpdateAsync(RolesViewModel model);
}
