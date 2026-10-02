using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Request.Roles;
using System.Security.Claims;

namespace PorAyG.Data.Repositorio;

public class RolRepositorio : BaseValidationRepositorio, IRolRepositorio
{
    private readonly RoleManager<Roles> _roleManager;
    private readonly ApplicationDbContext _context;

    public RolRepositorio(RoleManager<Roles> roleManager, ApplicationDbContext context)
    {
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IQueryable<Roles>> GetQueryable() =>
        _roleManager.Roles.AsQueryable();

    public async Task<Roles?> GetByIdAsync(Guid id)
    {
        var entidad = await _roleManager.Roles.FirstOrDefaultAsync(x => x.Id == id);
        return entidad;
    }

    public async Task<IEnumerable<IdentityRoleClaim<Guid>>> GetRolesClaims(Guid rolId) =>
        await _context.RoleClaims
        .Where(x => x.RoleId == rolId)
        .ToListAsync();

    public async Task<ValidationResult> AddAsync(Roles entidad, List<ControllerAccionesRequest> modulos)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var resultado = await _roleManager.CreateAsync(entidad);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors
                    .Add(new ValidationFailure("Rol", error.Description));
            }
            else
            {
                var rolcreado = await _roleManager.FindByNameAsync(entidad.Name!);

                if (rolcreado is null)
                {
                    validacion.Errors.Add(new ValidationFailure("Rol", "Los permiso no se guardaron"));
                    return;
                }

                var claims = modulos
                    .SelectMany(m => new[]
                    {
                        (m.NombreController, m.Permisos.Ver),
                        (m.NombreController, m.Permisos.Crear),
                        (m.NombreController, m.Permisos.Editar),
                        (m.NombreController, m.Permisos.Desactivar),
                    })
                    .Where(x => !string.IsNullOrEmpty(x.Item1) && !string.IsNullOrEmpty(x.Item2))
                    .Select(x => new Claim(x.Item1!, x.Item2!))
                    .ToList();

                foreach (var claim in claims)
                {
                    var addResult = await _roleManager.AddClaimAsync(rolcreado, claim);
                    if (!addResult.Succeeded)
                    {
                        foreach (var error in addResult.Errors)
                            validacion.Errors.Add(new ValidationFailure("Permisos", error.Description));

                        return;
                    }
                }
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Roles entidad, List<ControllerAccionesRequest> modulos)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var resultado = await _roleManager.UpdateAsync(entidad);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors.Add(
                        new ValidationFailure("Rol", error.Description));
            }
            else
            {
                var claimsActuales = await _roleManager.GetClaimsAsync(entidad);
                foreach (var claim in claimsActuales)
                {
                    var removeResult = await _roleManager.RemoveClaimAsync(entidad, claim);
                    if (!removeResult.Succeeded)
                    {
                        foreach (var error in removeResult.Errors)
                            validacion.Errors.Add(new ValidationFailure("Permisos", error.Description));

                        return;
                    }
                }

                var claims = modulos
                    .SelectMany(m => new[]
                    {
                        (m.NombreController, m.Permisos.Ver),
                        (m.NombreController, m.Permisos.Crear),
                        (m.NombreController, m.Permisos.Editar),
                        (m.NombreController, m.Permisos.Desactivar),
                    })
                    .Where(x => !string.IsNullOrEmpty(x.Item1) && !string.IsNullOrEmpty(x.Item2))
                    .Select(x => new Claim(x.Item1!, x.Item2!))
                    .ToList();

                foreach (var claim in claims)
                {
                    var addResult = await _roleManager.AddClaimAsync(entidad, claim);
                    if (!addResult.Succeeded)
                    {
                        foreach (var error in addResult.Errors)
                            validacion.Errors.Add(new ValidationFailure("Permisos", error.Description));

                        return;
                    }
                }
            }
        });

    }

    public async Task<ValidationResult> DesactivateAsync(Roles entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var resultado = await _roleManager.UpdateAsync(entidad);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors.Add(
                        new ValidationFailure("Desactivar rol", error.Description));
            }

        });

    }

}
