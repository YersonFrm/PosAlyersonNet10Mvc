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
using PosAyG.Share.Ventas;

namespace PosAyG.Aplicacion.Servicios;

public class CajasApp : BaseAplicacion, ICajasApp
{
    private readonly ICajasRepositorio _cajasRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<CajasViewModel> _validator;

    public CajasApp(ICajasRepositorio cajasRepositorio,
                    IMapper mapper,
                    IValidator<CajasViewModel> validator)
    {
        _cajasRepositorio = cajasRepositorio;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<CajasViewModel>> GetAllAsync() =>
        await _cajasRepositorio.GetQueryable()
              .ProjectTo<CajasViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<DtResult<CajasViewModel>> GetAllQueryAsync(DtParameters dtParameters, Guid? sucursalId = null) =>
               _cajasRepositorio.GetQueryable(sucursalId)
              .ProjectTo<CajasViewModel>(_mapper.ConfigurationProvider)
              .AplicarFiltroGenerico(dtParameters);

    public async Task<CajasViewModel?> GetPorUsuarioIdAsync(Guid usuarioId)
    {
        var query = _cajasRepositorio.GetQueryable();
        return await query
            .ProjectTo<CajasViewModel>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(x => x.UsuarioId == usuarioId);
    }

    public async Task<IEnumerable<CajasAbiertasViewModel>> GetCajasAbiertasAsync(Guid? sucursalId = null)
    {
        var query = _cajasRepositorio.GetQueryable(sucursalId);
        return await query
              .ProjectTo<CajasAbiertasViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();
    }

    public async Task<IEnumerable<CortesCajas>> GetCortesCajasByCajaIdAsync(Guid cajaId)
    {
        var query = _cajasRepositorio.GetQueryable();
        return await query
               .Where(x => x.Id == cajaId)
               .ProjectTo<CortesCajas>(_mapper.ConfigurationProvider)
               .OrderByDescending(x => x.Fecha)
               .ToListAsync();
    }

    public async Task<CajasViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _cajasRepositorio.GetByIdAsync(id);
        return _mapper.Map<CajasViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(CajasViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Caja>(viewModel);
            var resultado = await _cajasRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(CajasViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Caja>(viewModel);
            var resultado = await _cajasRepositorio.UpdateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Caja", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _cajasRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Caja", "El registro no existe."));
                return;
            }
            var resultado = await _cajasRepositorio.InactivateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Caja", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _cajasRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Caja", "El registro no existe."));
                return;
            }
            var resultado = await _cajasRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }


}
