using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using System.Security.Claims;

namespace PorAyG.Data.Repositorio;

public class UsuarioRepositorio : BaseRepositorio, IUsuarioRepositorio
{
    private readonly UserManager<Usuarios> _userManager;
    private readonly SignInManager<Usuarios> _signInManager;
    private readonly RoleManager<Roles> _roleManager;
    private readonly ICajasRepositorio _cajasRepositorio;

    public UsuarioRepositorio(UserManager<Usuarios> userManager,
                              SignInManager<Usuarios> signInManager,
                              ICajasRepositorio cajasRepositorio,
                              RoleManager<Roles> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _cajasRepositorio = cajasRepositorio;
        _roleManager = roleManager;
    }

    public async Task<IQueryable<Usuarios>> GetQueryable() => 
        _userManager.Users
        .Include(x => x.Roles)
        .AsQueryable();
    public async Task<Usuarios?> GetByIdAsync(Guid id) => 
        await _userManager.Users
        .Include(x => x.Roles)
        .FirstOrDefaultAsync(x => x.Id == id);
    public async Task<IList<Claim>?> GetClaimsUserAsync(Guid usuarioId)
    {
        var usuario = await GetByIdAsync(usuarioId);

        if (usuario == null) return null;

        return await _userManager.GetClaimsAsync(usuario);
    }
    public async Task<IList<string>> GetRolByUsuario(Usuarios entidad) =>
        await _userManager.GetRolesAsync(entidad);

    public async Task<ValidationResult> LoginAsync(string username,
                                                   string password,
                                                   bool recordar)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var usuario = await _userManager.FindByNameAsync(username);
            if (usuario == null)
            {
                validacion.Errors.Add(new ValidationFailure("Login", "Usuario no existe"));
                return;
            }
            if (usuario.LockoutEnabled)
            {
                validacion.Errors.Add(new ValidationFailure("Login", "Usuario bloqueado"));
                return;
            }
            var resultado = await _signInManager.PasswordSignInAsync(usuario,
                                                                     password,
                                                                     isPersistent: recordar,
                                                                     lockoutOnFailure: false);
            if (!resultado.Succeeded)
            {
                switch (resultado)
                {
                    case var r when r.IsLockedOut:
                        validacion.Errors.Add(new ValidationFailure("Login",
                            "Tu cuenta está bloqueada temporalmente, intenta más tarde"));
                        break;

                    case var r when r.IsNotAllowed:
                        validacion.Errors.Add(new ValidationFailure("Login",
                            "No tienes permiso para iniciar sesión, verifica tu cuenta"));
                        break;

                    case var r when r.RequiresTwoFactor:
                        validacion.Errors.Add(new ValidationFailure("Login",
                            "Se requiere autenticación de dos factores"));
                        break;

                    default:
                        validacion.Errors.Add(new ValidationFailure("Login",
                            "Usuario o contraseña incorrectos"));
                        break;
                }
            }

        });
    }

    public async Task<ValidationResult> AddAsync(Usuarios entidad,
                                                 string password,
                                                 Guid rolId,
                                                 List<Guid> SucursalesAsignadas,
                                                 List<string> PermisosEspeciales)
    {
        return await EjecutarAsync(async (validacion) =>
        {            
            var resultado = await _userManager.CreateAsync(entidad, password);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors.Add(
                        new ValidationFailure("Creacion de usuario", error.Description));
            }
            else
            {
                var roldb = await _roleManager.FindByIdAsync(rolId.ToString());
                
                if (roldb != null && !string.IsNullOrEmpty(roldb.Name))
                {
                    await _userManager.AddToRoleAsync(entidad, roldb.Name);


                    // ← Guardar sucursales como claims
                    var claimsActuales = await _userManager.GetClaimsAsync(entidad);

                    // Eliminar sucursales anteriores
                    foreach (var claim in claimsActuales.Where(x => x.Type == "SucursalId"))
                        await _userManager.RemoveClaimAsync(entidad, claim);

                    // Agregar nuevas
                    foreach (var sucursalId in SucursalesAsignadas)
                        await _userManager.AddClaimAsync(entidad,
                            new Claim("SucursalId", sucursalId.ToString()));

                    // Eliminar permisos especiales anteriores
                    foreach (var claim in claimsActuales.Where(x => x.Type == "PermisoEspecial"))
                        await _userManager.RemoveClaimAsync(entidad, claim);

                    // Agregar nuevos
                    foreach (var permiso in PermisosEspeciales)
                        await _userManager.AddClaimAsync(entidad,
                            new Claim("PermisoEspecial", permiso));
                }                    
                else
                {
                    validacion.Errors.Add(new ValidationFailure("Creacion de usuario", "Rol no encontrado"));
                }
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Usuarios entidad,
                                                    Guid rolId,
                                                    List<Guid> SucursalesAsignadas,
                                                    List<string> PermisosEspeciales)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var resultado = await _userManager.UpdateAsync(entidad);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors.Add(
                        new ValidationFailure("Usuario", error.Description));
            }
            else
            {
                var roldb = await _roleManager.FindByIdAsync(rolId.ToString());

                if (roldb != null && !string.IsNullOrEmpty(roldb.Name))
                {
                    var rolesActuales = await _userManager.GetRolesAsync(entidad);
                    await _userManager.RemoveFromRolesAsync(entidad, rolesActuales);
                    await _userManager.AddToRoleAsync(entidad, roldb.Name);
                }
                else
                {
                    validacion.Errors.Add(new ValidationFailure($"Roles", "Rol no encontrado"));
                }

                // ← Guardar sucursales como claims
                var claimsActuales = await _userManager.GetClaimsAsync(entidad);

                // Eliminar sucursales anteriores
                foreach (var claim in claimsActuales.Where(x => x.Type == "SucursalId"))
                    await _userManager.RemoveClaimAsync(entidad, claim);

                // Agregar nuevas
                foreach (var sucursalId in SucursalesAsignadas)
                    await _userManager.AddClaimAsync(entidad,
                        new Claim("SucursalId", sucursalId.ToString()));

                // Eliminar permisos especiales anteriores
                foreach (var claim in claimsActuales.Where(x => x.Type == "PermisoEspecial"))
                    await _userManager.RemoveClaimAsync(entidad, claim);

                // Agregar nuevos
                foreach (var permiso in PermisosEspeciales)
                    await _userManager.AddClaimAsync(entidad,
                        new Claim("PermisoEspecial", permiso));
            }

        });

    }

    public async Task<ValidationResult> UpdateMyProfileAsync(Usuarios entidad , string password)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var resultado = await _userManager.UpdateAsync(entidad);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validacion.Errors.Add(new ValidationFailure("Usuarios", error.Description));
            }


            if (!string.IsNullOrEmpty(password) && validacion.IsValid)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(entidad);
                var resultadoPassword = await _userManager.ResetPasswordAsync(entidad, token, password);

                if (!resultadoPassword.Succeeded)
                {
                    foreach (var error in resultadoPassword.Errors)
                        validacion.Errors.Add(new ValidationFailure("Contraseña", error.Description));

                }
            }

        });

    }

    public async Task<ValidationResult> CambiarClave(Usuarios entidad, string viejaClave, string nuevaClave)
    {   
        return await EjecutarAsync(async (validar) =>
        {
            var resultado = await _userManager.ChangePasswordAsync(entidad, viejaClave, nuevaClave);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(
                        new ValidationFailure("Cambio de clave", error.Description));
            }
        });
    }

    public async Task<ValidationResult> ResetearClave(Usuarios entidad, string nuevaClave = "")
    {  
        return await EjecutarAsync(async (validar) =>
        {
            //SI LLEGA VACIO, SE ASIGNA UNA CLAVE POR DEFECTO
            nuevaClave = string.IsNullOrEmpty(nuevaClave)
                ? nuevaClave = "*Pa123456"
                : nuevaClave;


            var token = await _userManager.GeneratePasswordResetTokenAsync(entidad);
            var resultado = await _userManager.ResetPasswordAsync(entidad, token, nuevaClave);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(
                        new ValidationFailure("Cambio de clave", error.Description));
            }

        });
    }

    public async Task<ValidationResult> BloquearUsuario(Usuarios entidad)
    {   
        return await EjecutarAsync(async (validar) =>
        {
            if (!entidad.LockoutEnabled)
            {
                var resultadobloqueo = await _userManager.SetLockoutEnabledAsync(entidad, true);
                var fechaFinalBloqueo = await _userManager.SetLockoutEndDateAsync(entidad, DateTime.Now.AddYears(5));

                if (!resultadobloqueo.Succeeded || !fechaFinalBloqueo.Succeeded)
                {
                    foreach (var error in resultadobloqueo.Errors)
                        validar.Errors.Add(
                            new ValidationFailure("Bloqueo usuario", error.Description));

                    foreach (var error in fechaFinalBloqueo.Errors)
                        validar.Errors.Add(
                            new ValidationFailure("Bloqueo usuario", error.Description));
                }
            }
            else
            {
                var fechaFinalDesBloqueo = await _userManager.SetLockoutEndDateAsync(entidad, new DateTime(2000, 1, 1));
                var resultadoDesbloqueo = await _userManager.SetLockoutEnabledAsync(entidad, false);

                if (!resultadoDesbloqueo.Succeeded && !fechaFinalDesBloqueo.Succeeded)
                {
                    foreach (var error in resultadoDesbloqueo.Errors)
                        validar.Errors.Add(
                            new ValidationFailure("Desbloqueo usuario", error.Description));

                    foreach (var error in fechaFinalDesBloqueo.Errors)
                        validar.Errors.Add(
                            new ValidationFailure("Desbloqueo usuario", error.Description));
                }
            }
        });
    }

    public async Task<ValidationResult> CerrarSession()
    {
        return await EjecutarAsync(async (validar) =>
        {
            await _signInManager.SignOutAsync();
        });
    }

}
