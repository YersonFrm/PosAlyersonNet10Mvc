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
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels;

namespace PosAyG.Aplicacion.Servicios;

public class ClientesApp : BaseAplicacion, IClienteApp
{
    private readonly IClienteRepositorio _clienteRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<ClientesViewModel> _validator;

    public ClientesApp(IClienteRepositorio clienteRepositorio,
                      IMapper mapper,
                      IValidator<ClientesViewModel> validator)
    {
        _clienteRepositorio = clienteRepositorio;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<ClientesViewModel>> GetAllAsync() =>
        _clienteRepositorio
        .GetQueryable()
        .ProjectTo<ClientesViewModel>(_mapper.ConfigurationProvider);

    public async Task<DtResult<ClientesQuerys>> GetAllQueryAsync(DtParameters dtParameters) =>
        _clienteRepositorio
        .GetQueryable()
        .ProjectTo<ClientesQuerys>(_mapper.ConfigurationProvider)
        .AplicarFiltroGenerico(dtParameters);

    public async Task<ClientesViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _clienteRepositorio.GetByIdAsync(id);
        return _mapper.Map<ClientesViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(ClientesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Clientes>(viewModel);
            var resultado = await _clienteRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(ClientesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var existeEntidad = await _clienteRepositorio.GetByIdAsync(viewModel.Id);

            if (existeEntidad == null)
            {
                validar.Errors.Add(new("Cliente","El cliente no existe"));
                return;
            }

            var entidad = _mapper.Map(viewModel, existeEntidad);

            var resultado = await _clienteRepositorio.UpdateAsync(entidad);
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
            var entidad = await _clienteRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _clienteRepositorio.InactivateAsync(entidad);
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
            var entidad = await _clienteRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _clienteRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

}
