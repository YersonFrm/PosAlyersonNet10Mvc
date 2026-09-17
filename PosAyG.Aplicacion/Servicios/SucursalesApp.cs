using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Servicios;

public class SucursalesApp : BaseAplicacion, ISucursalesApp
{
    private readonly ISucursalesRepositorio _sucursalesRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<SucursalesViewModel> _validator;

    public SucursalesApp(ISucursalesRepositorio sucursalesRepositorio,
                         IMapper mapper,
                         IValidator<SucursalesViewModel> validator)
    {
        _sucursalesRepositorio = sucursalesRepositorio;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<SucursalesViewModel>> GetAllAsync(bool sinFiltro = false)
    {
        var entidades = await _sucursalesRepositorio.GetQueryable(sinFiltro);
        return _mapper.Map<IEnumerable<SucursalesViewModel>>(entidades);
    }

    public async Task<DtResult<ClientesQuerys>> GetAllQueryAsync(DtParameters dtParameters)
    {
        var query = await _sucursalesRepositorio.GetQueryable();
        var queryFilter = query.ProjectTo<ClientesQuerys>(_mapper.ConfigurationProvider);
        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }

    public async Task<SucursalesViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _sucursalesRepositorio.GetByIdAsync(id);
        return _mapper.Map<SucursalesViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(SucursalesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Sucursales>(viewModel);

            if (viewModel.Logo != null && viewModel.Logo.Length > 0)
            {
                using var ms = new MemoryStream();
                await viewModel.Logo.CopyToAsync(ms);
                entidad.Logo = ms.ToArray();
            }

            var resultado = await _sucursalesRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(SucursalesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Sucursales>(viewModel);

            if (viewModel.Logo != null && viewModel.Logo.Length > 0)
            {
                using var ms = new MemoryStream();
                await viewModel.Logo.CopyToAsync(ms);
                entidad.Logo = ms.ToArray();
            }

            var resultado = await _sucursalesRepositorio.UpdateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> InactivateAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _sucursalesRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _sucursalesRepositorio.InactivateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> DeleteAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _sucursalesRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _sucursalesRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
