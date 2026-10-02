using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Share.ViewsModels.Admin.RolesViewModels;

namespace PosAyG.Aplicacion.Servicios;

public class RolApp : BaseValidationAplicacion, IRolApp
{
    private readonly IRolRepositorio _rolRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<RolesViewModel> _validator;

    public RolApp(IRolRepositorio rolRepositorio, IMapper mapper, IValidator<RolesViewModel> validator)
    {
        _rolRepositorio = rolRepositorio;
        _mapper = mapper;
        _validator = validator;
    }
    public async Task<IEnumerable<RolesViewModel>> GetAllAsync()
    {
        var entidades = await _rolRepositorio.GetQueryable();
        return _mapper.Map<IEnumerable<RolesViewModel>>(entidades);
    }
    public async Task<DtResult<RolesQuerys>> GetAllQueryAsync(DtParameters dtParameters)
    {
        var query = await _rolRepositorio.GetQueryable();
        var queryFilter = query.ProjectTo<RolesQuerys>(_mapper.ConfigurationProvider);
        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }
    public async Task<IEnumerable<RolesClaimsViewModel>>GetRolesClaims(Guid rolId)
    {
        var entidades = await _rolRepositorio.GetRolesClaims(rolId);
        return _mapper.Map<List<RolesClaimsViewModel>>(entidades);
    }
    public async Task<RolesViewModel?> GetById(Guid Id)
    {
        var entidad = await _rolRepositorio.GetByIdAsync(Id);
        return _mapper.Map<RolesViewModel>(entidad);
    }
    public async Task<ValidationResult> AddAsync(RolesViewModel model)
    {
        return await EjecutarAsync(model, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Roles>(model);
            var resultado = await _rolRepositorio.AddAsync(entidad, model.Modulos);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> UpdateAsync(RolesViewModel model)
    {
        return await EjecutarAsync(model, _validator, async (validar) =>
        {
            var entidaddb = await _rolRepositorio.GetByIdAsync(model.Id);

            if (entidaddb == null)
            {
                validar.Errors.Add(new ValidationFailure("Rol", "Rol no encontrado"));
                return;
            }
            var resultado = await _rolRepositorio.UpdateAsync(entidaddb, model.Modulos);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> DesactivateAsync(Guid Id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _rolRepositorio.GetByIdAsync(Id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Rol", "Rol no encontrado"));
                return;
            }

            entidad.Estado = false;
            var resultado = await _rolRepositorio.DesactivateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

}
