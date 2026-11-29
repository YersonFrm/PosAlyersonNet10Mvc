using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class CajasRepositorio : BaseValidationRepositorio, ICajasRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;
    private readonly UserManager<Usuarios> _userManager;

    public CajasRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios, UserManager<Usuarios> userManager)
    {
        _context = context;
        _sessionServicios = sessionServicios;
        _userManager = userManager;
    }

    public IQueryable<Caja> GetQueryable(Guid? sucursalId = null)
        => _context.Cajas
                   .Include(x => x.Usuario)
                   .Include(x => x.Sucursal)
                   .AsSplitQuery()
                   .FiltrarPorSucursalesAsignadas(_sessionServicios, sucursalId, x => x.SucursalId)
                   .AsQueryable();

    public async Task<Caja?> GetByIdAsync(Guid id)
        => await _context.Cajas
                         .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Caja?> GetByUsuarioIdAsync(Guid id)
        => await _context.Cajas                         
                         .FirstOrDefaultAsync(x => x.UsuarioId == id);

    public async Task<ValidationResult> AddAsync(Caja entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            if (await _context.Cajas.AnyAsync(x => x.Nombre == entidad.Nombre))
            {
                validacion.Errors.Add(new ValidationFailure("Caja", "La caja ya existe."));
            }

            if (entidad.UsuarioId.HasValue)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == entidad.UsuarioId.Value);

                if (user is null)
                {
                    validacion
                    .Errors
                    .Add(new ValidationFailure($"Usuario error", $"Usuario no encontrado"));

                    return;
                }

                if (await _context.Cajas.FirstOrDefaultAsync(x => x.UsuarioId == entidad.UsuarioId.Value && x.SucursalId == entidad.SucursalId) is { } caja)
                {
                    validacion
                    .Errors
                    .Add(new ValidationFailure($"Usuario {user?.NombreCompleto}", $"El usuario ya esta asignado a la caja: {caja.Nombre}"));

                    return;
                }

                var estaAsignadoEnOtraCaja = await _context.Cajas
                    .AsNoTracking()
                    .Include(x => x.Sucursal)
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(x => x.UsuarioId == entidad.UsuarioId.Value);

                if (estaAsignadoEnOtraCaja != null)
                {
                    validacion  
                    .Errors
                    .Add(new ValidationFailure(
                        $"Usuario {user?.NombreCompleto}",
                        $"Ya esta asignado a la caja: {estaAsignadoEnOtraCaja?.Nombre} de la sucursal: {estaAsignadoEnOtraCaja?.Sucursal?.Nombre}"));

                    return;
                }

                //Validar que el usuario este asignado a esa sucursal
                if (!await _context.UserClaims.AnyAsync(x => x.UserId == entidad.UsuarioId && x.ClaimType == "SucursalId" && x.ClaimValue == entidad.SucursalId.ToString()))
                {
                    string nombreUser = user != null ? user.NombreCompleto : string.Empty;

                    var sucursal = await _context.Sucursales.FirstOrDefaultAsync(x => x.Id == entidad.SucursalId);
                    string nombreSucursal = sucursal != null ? sucursal.Nombre : string.Empty;

                    validacion
                    .Errors
                    .Add(new ValidationFailure(nombreUser, $"No esta asignado a la sucursal {nombreSucursal}, debe primero asignarlo"));
                }

            }

            if (validacion.IsValid)
            {
                await _context.Cajas.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> AddAsync(List<Caja> entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            foreach (var entidad in entidad)
            {
                var sucursal = await _context.Sucursales.FirstOrDefaultAsync(x => x.Id == entidad.SucursalId);
                string nombreSucursal = sucursal != null ? sucursal.Nombre : string.Empty;

                //VALIDAR QUE NO EXISTA UNA CAJA ABIERTA PARA EL USUARIO
                if (await _context.Cajas.AnyAsync(x => x.Nombre.Contains(entidad.Nombre) && x.SucursalId == entidad.SucursalId))
                {
                    validacion
                    .Errors
                    .Add(new ValidationFailure(entidad.Nombre, $"Ya existe este nombre"));
                }

                //SI VIENE UN USUARIO ID, VALIDAR QUE ESTE NO ESTE ASIGNADO A OTRA CAJA
                if (entidad.UsuarioId.HasValue)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == entidad.UsuarioId.Value);
                    string nombreUser = user != null ? user.NombreCompleto : string.Empty;

                    if (await _context.Cajas.FirstOrDefaultAsync(x => x.UsuarioId == entidad.UsuarioId.Value) is { } caja)
                    {
                        validacion
                        .Errors
                        .Add(new ValidationFailure(nombreUser, $"Ya es asignado en {caja.Sucursal.Nombre}, Caja : {caja.Nombre}"));
                    }

                    //Validar que el usuario este asignado a esa sucursal
                    if (!await _context.UserClaims.AnyAsync(x => x.UserId == entidad.UsuarioId && x.ClaimType == "SucursalId" && x.ClaimValue == entidad.SucursalId.ToString()))
                    {
                        validacion
                        .Errors
                        .Add(new ValidationFailure(nombreUser, $"No esta asignado a la sucursal {nombreSucursal}, debe primero asignarlo"));
                    }  
                }
            }


            if (validacion.IsValid)
            {
                await _context.Cajas.AddRangeAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(Caja entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            var entidadDb = await _context.Cajas
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == entidad.Id);

            if (entidadDb is null)
            {
                validacion.Errors.Add(
                        new ValidationFailure(
                        "Caja", 
                        $"Error, al buscar esta caja"));
                return;
            }

            //VALIDAR QUE NO EXISTA UNA CAJA ABIERTA PARA EL USUARIO
            if (await _context.Cajas.AnyAsync(x => x.Nombre.Contains(entidad.Nombre) && x.Id != entidad.Id && x.SucursalId == entidad.SucursalId))
            {
                validacion.Errors.Add(
                        new ValidationFailure(
                        "Nombre", 
                        $"Ya existe este nombre"));
            }
            //SI VIENE UN USUARIO ID, VALIDAR QUE ESTE NO ESTE ASIGNADO A OTRA CAJA
            if (entidad.UsuarioId.HasValue)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == entidad.UsuarioId.Value);
                if (await _context.Cajas
                    .Include(x => x.Sucursal)
                    .FirstOrDefaultAsync(x => x.UsuarioId == entidad.UsuarioId.Value && x.Id != entidad.Id) is { } caja)
                {

                    validacion.Errors.Add(
                        new ValidationFailure(
                        $"Usuario {user?.NombreCompleto}",
                        $"Ya esta asignado a la caja: {caja?.Nombre} de la sucursal: {caja?.Sucursal?.Nombre}"));
                }


                //Validar que el usuario este asignado a esa sucursal
                if (!await _context.UserClaims.AnyAsync(x => x.UserId == entidad.UsuarioId && x.ClaimType == "SucursalId" && x.ClaimValue == entidad.SucursalId.ToString()))
                {
                    string nombreUser = user != null ? user.NombreCompleto : string.Empty;

                    var sucursal = await _context.Sucursales.FirstOrDefaultAsync(x => x.Id == entidad.SucursalId);
                    string nombreSucursal = sucursal != null ? sucursal.Nombre : string.Empty;

                    validacion
                    .Errors
                    .Add(new ValidationFailure(nombreUser, $"No esta asignado a la sucursal {nombreSucursal}, debe primero asignarlo"));
                }
            }

            //VALIDAR SI LA CAJA ESTA ABIERTA, VALIDAR DE QUE EL USAURIO NO SE PUEDA CAMBIAR
            if (entidadDb.Estado == CajasEstadoEnum.Abierta && entidad.UsuarioId != entidadDb.UsuarioId)
            {
                validacion.Errors.Add(
                        new ValidationFailure(
                        "Cajero", $"La caja esta abierta, " +
                        $"no puede cambiar de usario hasta que este la cierre"));
            }

            if (validacion.IsValid)
            {
                _context.Cajas.Update(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }

    public async Task<ValidationResult> InactivateAsync(Caja entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            entidad.Estado = CajasEstadoEnum.Suspendida;
            _context.Cajas.Update(entidad);
            await _context.SaveChangesAsync();
        });
    }

    public async Task<ValidationResult> DeleteAsync(Caja entidad)
    {
        return await EjecutarAsync(async (validacion) =>
        {
            _context.Cajas.Remove(entidad);
            await _context.SaveChangesAsync();
        });
    }

    //CASO EXCEPCIONAL, PARA PODER VER TODAS LAS CAJAS, INDEPENDIENTE DE LA SUCURSAL
    public IQueryable<Caja> GetQueryableIgnoreFilter(Guid? sucursalId = null)
        => _context.Cajas
                   .IgnoreQueryFilters()
                   .Include(x => x.Usuario)
                   .Include(x => x.Sucursal)
                   .AsSplitQuery()               
                   .AsQueryable();


}
