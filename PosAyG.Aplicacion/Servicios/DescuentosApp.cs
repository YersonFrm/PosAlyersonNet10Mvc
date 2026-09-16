using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class DescuentosApp : BaseAplicacion, IDescuentosApp
{
    private readonly IDescuentosRepositorio _descuentosServicios;
    private readonly IMapper _mapper;
    private readonly IValidator<DescuentosViewModel> _validator;

    public DescuentosApp(IDescuentosRepositorio descuentosServicios,
                         IMapper mapper,
                         IValidator<DescuentosViewModel> validator)
    {
        _descuentosServicios = descuentosServicios;
        _mapper = mapper;
        _validator = validator;
    }
    public async Task<IEnumerable<ProductosViewModel>> GetAllAsync()
    {
        var entidades = _descuentosServicios.GetQueryable();
        return _mapper.Map<IEnumerable<ProductosViewModel>>(entidades);
    }
    public async Task<DtResult<DescuentosQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null,
                                                                   string? fechaDesde = null,
                                                                   string? fechaHasta = null,
                                                                   Guid? sucursalId = null)
    {
        var query = _descuentosServicios.GetQueryable(sucursalId);

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.FechaExpiracion >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.FechaExpiracion <= hasta.AddDays(1).AddSeconds(-1));

        var queryFilter = query.ProjectTo<DescuentosQuerys>(_mapper.ConfigurationProvider);

        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }
    public async Task<IEnumerable<DescuentosViewModel>> ObtenerDescuentosActivos()
    {
        var query = _descuentosServicios.GetQueryable();
        query = query.Where(x => x.Estado && x.FechaExpiracion > DateTime.Now);
        return _mapper.Map<IEnumerable<DescuentosViewModel>>(query);
    }
    public async Task<ValidationResult> AddAsync(DescuentosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Descuentos>(viewModel);
            var resultado = await _descuentosServicios.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> UpdateAsync(DescuentosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Descuentos>(viewModel);
            var resultado = await _descuentosServicios.UpdateAsync(entidad);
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
            var entidad = await _descuentosServicios.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _descuentosServicios.InactivateAsync(entidad);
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
            var entidad = await _descuentosServicios.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _descuentosServicios.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
