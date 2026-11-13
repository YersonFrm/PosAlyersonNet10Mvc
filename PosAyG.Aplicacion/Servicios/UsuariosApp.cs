using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin.UsuariosViewModels;
using PuntodeVentaAlyersonMVCNetCore10.Areas.Admin.Models._4.__ViewsModels;

namespace PosAyG.Aplicacion.Servicios;

public class UsuariosApp : BaseValidationAplicacion, IUsuariosApp
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly ICajasRepositorio _cajasRepositorio;
    private readonly ISessionServicios _sessionServicios;
    private readonly IMapper _mapper;
    private readonly IValidator<MiPerfilViewModel> _validatorPerfilUsuario;


    public UsuariosApp(IUsuarioRepositorio usuarioRepositorio,
                       IMapper mapper,
                       ICajasRepositorio cajasRepositorio,
                       IValidator<MiPerfilViewModel> validatorPerfilUsuario,
                       ISessionServicios sessionServicios)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _mapper = mapper;
        _cajasRepositorio = cajasRepositorio;
        _validatorPerfilUsuario = validatorPerfilUsuario;
        _sessionServicios = sessionServicios;
    }

    public async Task<IEnumerable<UsuariosViewModel>> GetAllAsync() =>
        await _usuarioRepositorio.GetQueryable()
              .ProjectTo<UsuariosViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<EditarUsuarioViewModel?> GetById(Guid Id)
    {
        var entidad = await _usuarioRepositorio.GetByIdAsync(Id);
        return _mapper.Map<EditarUsuarioViewModel>(entidad);

    }

    public async Task<MiPerfilViewModel?> GetMyProfileById()
    {
        var entidad = await _usuarioRepositorio.GetByIdAsync(_sessionServicios.ObtenerUserId());
        return _mapper.Map<MiPerfilViewModel>(entidad);
    }

    public async Task<DtResult<UsuarioQuerys>> GetAllQueryAsync(DtParameters dtParameters) =>
        _usuarioRepositorio.GetQueryable()
        .ProjectTo<UsuarioQuerys>(_mapper.ConfigurationProvider)
        .AplicarFiltroGenerico(dtParameters);

    public async Task<List<Guid>> GetSucursalesAsignadas(Guid Id)
    {
        var entidad = await _usuarioRepositorio.GetClaimsUserAsync(Id);

        if (entidad == null) return new();

        return entidad.Where(x => x.Type == "SucursalId")
                    .Select(x => Guid.Parse(x.Value))
                    .ToList();
    }
    public async Task<List<string>> GetClaimsEspeciales(Guid Id)
    {
        var entidad = await _usuarioRepositorio.GetClaimsUserAsync(Id);

        if (entidad == null) return new();

        return entidad.Where(x => x.Type == "PermisoEspecial")
                                .Select(x => x.Value)
                                .ToList();
    }
    public async Task<ValidationResult> Login(string username, string password, bool recordar)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (string.IsNullOrEmpty(username))
            {
                validar.Errors.Add(new ValidationFailure("Usuario", "El nombre de usuario es obligatorio"));
            }

            if (string.IsNullOrEmpty(password))
            {
                validar.Errors.Add(new ValidationFailure("Clave", "La clave es obligatoria"));
            }

            if (validar.IsValid)
            {
                var resultado = await _usuarioRepositorio.LoginAsync(username, password, recordar);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }
        });

    }
    public async Task<ValidationResult> AddAsync(CrearUsuarioViewModel model)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (!model.SucursalesAsignadas.Any())
            {
                validar.Errors.Add(new ValidationFailure("Sucursales", "Debe seleccionar al menos una sucursal"));
                return;
            }

            if (model.SucursalesAsignadas != null && model.SucursalesAsignadas.Count() == 1)
            {
                if (model.PermisosEspeciales.Any(x => x == "gestionar_sucursales_asignadas"))
                {
                    validar.Errors.Add(new ValidationFailure("Permisos", "Para aplicar el permiso [Gestionar Sucurslaes Asignadas] debe seleccionar al menos 2 sucursales"));
                    return;
                }
            }

            var entidad = _mapper.Map<Usuarios>(model);
            var resultado = await _usuarioRepositorio.AddAsync(entidad,
                                                               model.Password,
                                                               model.RolId, 
                                                               model.SucursalesAsignadas ?? new(),
                                                               model.PermisosEspeciales);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);

        });
    }
    public async Task<ValidationResult> UpdateAsync(EditarUsuarioViewModel model)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var usuario = await _usuarioRepositorio.GetByIdAsync(model.Id);

            if (usuario == null)
            {
                validar.Errors.Add(new ValidationFailure("Usuario", "Usuario no encontrado"));
                return;
            }

            if (!model.SucursalesAsignadas.Any())
            {
                validar.Errors.Add(new ValidationFailure("Sucursales", "Debe seleccionar al menos una sucursal"));
                return;
            }

            if (model.SucursalesAsignadas != null && model.SucursalesAsignadas.Count() == 1)
            {
                if (model.PermisosEspeciales.Any(x => x == "gestionar_sucursales_asignadas"))
                {
                    validar.Errors.Add(new ValidationFailure("Permisos", "Para aplicar el permiso [Gestionar Sucurslaes Asignadas] debe seleccionar al menos 2 sucursales"));
                    return;
                }
            }

            if (model.SucursalesAsignadas != null && model.SucursalesAsignadas.Count() > 1)
            {
                // Verificar si el usuario tiene una caja asignada
                var cajaAsignada = await _cajasRepositorio.GetByUsuarioIdAsync(model.Id);

                // Si el usuario tiene una caja asignada, no puede tener el permiso "gestionar_sucursales_asignadas"
                if (cajaAsignada != null && model.PermisosEspeciales.Any(x => x == "gestionar_sucursales_asignadas"))
                {
                    validar.Errors.Add(new ValidationFailure(
                        "Permisos/Usuario",
                        $"Este usuario ya tiene una caja asignada y no puede tener el permiso [Gestionar Sucurslaes Asignadas]"));
                    return;
                }
            }

            var entidad = _mapper.Map(model, usuario);
            var resultado = await _usuarioRepositorio.UpdateAsync(entidad,
                                                                  model.RolId,
                                                                  model.SucursalesAsignadas ?? new(),
                                                                  model.PermisosEspeciales);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);

        });
    }
    public async Task<ValidationResult> UpdateMyProfileAsync(MiPerfilViewModel model)
    {
        return await EjecutarAsync(model, _validatorPerfilUsuario, async (validar) =>
        {
            var userIdSesion = _sessionServicios.ObtenerUserId();
            if (model.Id != userIdSesion)
            {
                validar.Errors.Add(new ValidationFailure("Id",
                    "No tienes permiso para modificar este perfil."));
                return;
            }

            var usuario = await _usuarioRepositorio.GetByIdAsync(model.Id);
            if (usuario == null)
            {
                validar.Errors.Add(new ValidationFailure("Id", "Usuario no encontrado."));
                return;
            }

            if (validar.IsValid)
            {
                var entidad = _mapper.Map<Usuarios>(model);
                var resultado = await _usuarioRepositorio.UpdateMyProfileAsync(entidad, model.Password);
            }

        });
    }
    public async Task<ValidationResult> CambiarClave(Guid usuarioId, string viejaClave, string nuevaClave)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _usuarioRepositorio.GetByIdAsync(usuarioId);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Usuario", "Usuario no encontrado"));
                return;
            }

            if (validar.IsValid)
            {
                var resultado = await _usuarioRepositorio.CambiarClave(entidad, viejaClave, nuevaClave);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }

        });
    }
    public async Task<ValidationResult> ResetearClave(Guid usuarioId, string nuevaClave = "")
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _usuarioRepositorio.GetByIdAsync(usuarioId);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Usuario", "Usuario no encontrado"));
                return;
            }

            if (validar.IsValid)
            {
                var resultado = await _usuarioRepositorio.ResetearClave(entidad, nuevaClave);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }

        });
    }
    public async Task<ValidationResult> BloquearUsuario(Guid usuarioId)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _usuarioRepositorio.GetByIdAsync(usuarioId);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Usuario", "Usuario no encontrado"));
                return;
            }

            if (validar.IsValid)
            {
                var resultado = await _usuarioRepositorio.BloquearUsuario(entidad);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }

        });

    }
    public async Task<ValidationResult> CerrarSession()
    {
        return await EjecutarAsync(async (validar) =>
        {
            var resultado = await _usuarioRepositorio.CerrarSession();
        });
    }

}
