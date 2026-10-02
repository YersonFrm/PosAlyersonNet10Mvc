using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class CategoriasApp : BaseValidationAplicacion, ICategoriasApp
{
    private readonly ICategoriaRepositorio _categoriaRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<CategoriasViewModel> _validator;

    public CategoriasApp(ICategoriaRepositorio categoriaRepositorio,
                         IMapper mapper,
                         IValidator<CategoriasViewModel> validator)
    {
        _categoriaRepositorio = categoriaRepositorio;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<CategoriasViewModel>> GetAllAsync() =>
        _categoriaRepositorio
        .GetQueryable()
        .ProjectTo<CategoriasViewModel>(_mapper.ConfigurationProvider);
    public async Task<IEnumerable<CategoriasViewModel>> GetAllActivoAsync() =>
        _categoriaRepositorio
        .GetQueryable()
        .ProjectTo<CategoriasViewModel>(_mapper.ConfigurationProvider)
        .Where(x => x.Estado);
    public async Task<DtResult<CategoriasQuerys>> GetAllQueryAsync(DtParameters dtParameters) =>
        _categoriaRepositorio
        .GetQueryable()
        .ProjectTo<CategoriasQuerys>(_mapper.ConfigurationProvider)
        .AplicarFiltroGenerico(dtParameters);
    public async Task<CategoriasViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _categoriaRepositorio.GetByIdAsync(id);
        return _mapper.Map<CategoriasViewModel>(entidad);
    }
    public async Task<ValidationResult> AddAsync(CategoriasViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Categorias>(viewModel);
            var resultado = await _categoriaRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> UpdateAsync(CategoriasViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var existeEntidad = await _categoriaRepositorio.GetByIdAsync(viewModel.Id);

            if (existeEntidad == null)
            {
                validar.Errors.Add(new("Cliente", "El cliente no existe"));
                return;
            }

            var entidad = _mapper.Map(viewModel, existeEntidad);

            var resultado = await _categoriaRepositorio.UpdateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Categoria", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _categoriaRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Categoria", "La compañía no existe."));
                return;
            }
            var resultado = await _categoriaRepositorio.InactivateAsync(entidad);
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
            var entidad = await _categoriaRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _categoriaRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
