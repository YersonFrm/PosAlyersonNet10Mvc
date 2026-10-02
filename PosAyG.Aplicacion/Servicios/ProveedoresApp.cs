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
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class ProveedoresApp : BaseValidationAplicacion, IProveedoresApp
{
    private readonly IProveedorRepositorio _proveedorRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<ProveedoresViewModel> _validator;

    public ProveedoresApp(IProveedorRepositorio proveedorRepositorio,
                          IMapper mapper,
                          IValidator<ProveedoresViewModel> validator)
    {
        _proveedorRepositorio = proveedorRepositorio;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<ProveedoresViewModel>> GetAllAsync() =>
        await _proveedorRepositorio
             .GetQueryable()
             .ProjectTo<ProveedoresViewModel>(_mapper.ConfigurationProvider)
             .ToListAsync();

    public async Task<DtResult<ProveedoresQuerys>> GetAllQueryAsync(DtParameters dtParameters) =>
        _proveedorRepositorio
        .GetQueryable()
        .ProjectTo<ProveedoresQuerys>(_mapper.ConfigurationProvider)
        .AplicarFiltroGenerico(dtParameters);

    public async Task<IEnumerable<ProveedoresViewModel>> GetAllActiveAsync() =>
        await _proveedorRepositorio
              .GetQueryable()
              .Where(x => x.Estado)
              .ProjectTo<ProveedoresViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<ProveedoresViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _proveedorRepositorio.GetByIdAsync(id);
        return _mapper.Map<ProveedoresViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(ProveedoresViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Proveedores>(viewModel);
            var resultado = await _proveedorRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(ProveedoresViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = await _proveedorRepositorio.GetByIdAsync(viewModel.Id);

            if (entidad == null)
            {
                validar.Errors.Add(new("Proveedor", "El registro no existe"));
                return;
            }

            entidad = _mapper.Map(viewModel, entidad);
            var resultado = await _proveedorRepositorio.UpdateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Proveedor", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _proveedorRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Proveedor", "La compañía no existe."));
                return;
            }
            var resultado = await _proveedorRepositorio.InactivateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Proveedor", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _proveedorRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Proveedor", "La compañía no existe."));
                return;
            }
            var resultado = await _proveedorRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
