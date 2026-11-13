using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class EntradaMercanciasApp : BaseValidationAplicacion, IEntradaMercanciasApp
{
    private readonly IEntadaMercanciasRepositorio _entradaMercanciasRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<EntradaMercanciaViewModel> _validator;

    public EntradaMercanciasApp(IEntadaMercanciasRepositorio entradaMercanciasRepositorio,
                                IMapper mapper,
                                IValidator<EntradaMercanciaViewModel> validator)
    {
        _entradaMercanciasRepositorio = entradaMercanciasRepositorio;
        _mapper = mapper;
        _validator = validator;
    }


    public async Task<IEnumerable<EntradaMercanciaViewModel>> GetAllAsync() =>
        await _entradaMercanciasRepositorio
             .GetQueryable()
             .ProjectTo<EntradaMercanciaViewModel>(_mapper.ConfigurationProvider)
             .ToListAsync();

    public async Task<DtResult<EntradaMercanciaQuerys>> GetAllQueryAsync(DtParameters dtParameters,
                                                                         Guid? sucursalId = null,
                                                                         string? fechaDesde = null,
                                                                         string? fechaHasta = null)
    {
        var query = _entradaMercanciasRepositorio.GetQueryable();

        if (sucursalId.HasValue && sucursalId != Guid.Empty)
        {
            query = query.Where(x => x.SucursalId == sucursalId);
        }

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        return query.ProjectTo<EntradaMercanciaQuerys>(_mapper.ConfigurationProvider)
                    .AplicarFiltroGenerico(dtParameters);
    }

    public async Task<IEnumerable<EntradaMercanciaViewModel>> GetAllByProveedorId(Guid proveedorId) =>
        await _entradaMercanciasRepositorio.GetQueryable()
            .Where(x => x.ProveedorId == proveedorId)
            .ProjectTo<EntradaMercanciaViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<EntradaMercanciaViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _entradaMercanciasRepositorio.GetByIdAsync(id);
        return _mapper.Map<EntradaMercanciaViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(EntradaMercanciaViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<EntradasMercancias>(viewModel);
            var resultado = await _entradaMercanciasRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(EntradaMercanciaViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<EntradasMercancias>(viewModel);
            var resultado = await _entradaMercanciasRepositorio.UpdateAsync(entidad);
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
            var entidad = await _entradaMercanciasRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _entradaMercanciasRepositorio.InactivateAsync(entidad);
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
            var entidad = await _entradaMercanciasRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _entradaMercanciasRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> ConfirmarAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _entradaMercanciasRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }

            if (entidad.Estado != EntradaMercanciaEstadoEnum.Borrador)
            {
                validar.Errors.Add(new ValidationFailure("Estado",
                     "Solo se pueden confirmar entradas en estado Borrador."));
                return;
            }

            entidad.Estado = EntradaMercanciaEstadoEnum.Confirmada;
            var resultado = await _entradaMercanciasRepositorio.ConfirmarAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> ReabrirAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _entradaMercanciasRepositorio.GetByIdAsync(id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }

            if (entidad.Estado != EntradaMercanciaEstadoEnum.Borrador)
            {
                validar.Errors.Add(new ValidationFailure("Estado",
                    "Solo se pueden editar entradas en estado Borrador."));
                return;
            }

            entidad.Estado = EntradaMercanciaEstadoEnum.Borrador;
            var resultado = await _entradaMercanciasRepositorio.ReabrirAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
