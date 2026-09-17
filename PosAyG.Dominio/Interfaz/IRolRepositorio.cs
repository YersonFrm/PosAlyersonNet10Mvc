using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Request.Roles;

namespace PosAyG.Dominio.Interfaz;

public interface IRolRepositorio
{
    Task<ValidationResult> AddAsync(Roles entidad, List<ControllerAccionesRequest> modulos);
    Task<ValidationResult> DesactivateAsync(Roles entidad);
    Task<Roles?> GetByIdAsync(Guid id);
    Task<IQueryable<Roles>> GetQueryable();
    Task<IEnumerable<IdentityRoleClaim<Guid>>> GetRolesClaims(Guid rolId);
    Task<ValidationResult> UpdateAsync(Roles entidad, List<ControllerAccionesRequest> modulos);
}
