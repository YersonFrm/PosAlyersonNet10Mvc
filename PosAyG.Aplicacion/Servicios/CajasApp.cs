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
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.ViewsModels.Ventas.Ventas;

namespace PosAyG.Aplicacion.Servicios;

public class CajasApp : BaseValidationAplicacion, ICajasApp
{
    private readonly ICajasRepositorio _cajasRepositorio;
    private readonly ICajasCoretesRepositorio _cajasCoretesRepositorio;
    private readonly IMovimientosCajasRepositorio _movimientosCajasRepositorio;
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<CajasViewModel> _validator;
    private readonly IValidator<RegistrarMovimientoRequest> _Movimientovalidator;    
    private readonly ISessionServicios _sessionServicios;

    public CajasApp(ICajasRepositorio cajasRepositorio,
                    IMapper mapper,
                    IValidator<CajasViewModel> validator,
                    ISessionServicios sessionServicios,
                    IMovimientosCajasRepositorio movimientosCajasRepositorio,
                    IValidator<RegistrarMovimientoRequest> movimientovalidator,
                    IUsuarioRepositorio usuarioRepositorio,
                    ICajasCoretesRepositorio cajasCoretesRepositorio)
    {
        _cajasRepositorio = cajasRepositorio;
        _mapper = mapper;
        _validator = validator;
        _sessionServicios = sessionServicios;
        _movimientosCajasRepositorio = movimientosCajasRepositorio;
        _Movimientovalidator = movimientovalidator;
        _usuarioRepositorio = usuarioRepositorio;
        _cajasCoretesRepositorio = cajasCoretesRepositorio;
    }

    #region CAJAS

    public async Task<IEnumerable<CajasViewModel>> GetAllAsync() =>
        await _cajasRepositorio.GetQueryable()
              .ProjectTo<CajasViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<DtResult<CajasQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null, Guid? sucursalId = null) =>
               _cajasRepositorio.GetQueryable(sucursalId)
               .ProjectTo<CajasQuerys>(_mapper.ConfigurationProvider)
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
                .Where(x => x.Estado == CajasEstadoEnum.Abierta)
                .ProjectTo<CajasAbiertasViewModel>(_mapper.ConfigurationProvider)              
                .ToListAsync();
    }

    public async Task<IEnumerable<CajasCortesViewModel>> GetCortesCajasByCajaIdAsync(Guid cajaId)
    {
        var query = _cajasCoretesRepositorio.GetQueryable();
        return await query
               .Where(x => x.Id == cajaId)
               .ProjectTo<CajasCortesViewModel>(_mapper.ConfigurationProvider)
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
            if (_sessionServicios.IsSuperAdmin || _sessionServicios.PuedeGestionarSucursales)
            {
                var entidades = _mapper.Map(viewModel.Cajas, new List<Caja>());

                var resultado = await _cajasRepositorio.AddAsync(entidades);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }
            else
            {
                var entidad = _mapper.Map<Caja>(viewModel);
                var resultado = await _cajasRepositorio.AddAsync(entidad);
                foreach (var error in resultado.Errors)
                    validar.Errors.Add(error);
            }

        });
    }

    public async Task<ValidationResult> UpdateAsync(CajasViewModel viewModel)
    {
        if (viewModel.Cajas == null)
            viewModel.Cajas = new();

        viewModel.Cajas.Add(new()
        {
            Nombre = viewModel.Nombre,
            SucursalId = viewModel.SucursalId
        });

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

    #endregion

    #region MOVIMIENTOS CAJAS

    public async Task<IEnumerable<MovimientosCajaViewModel>> GetAllMovimientosAsync(string? fechaDesde = null,
                                                                                    string? fechaHasta = null,
                                                                                    Guid? cajaId = null,
                                                                                    string? tipo = null,
                                                                                    Guid? sucursalId = null)
    {
        var query = _movimientosCajasRepositorio.GetQueryable();

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (cajaId.HasValue)
            query = query.Where(x => x.CajaId == cajaId);

        if (!string.IsNullOrEmpty(tipo) && Enum.TryParse<MovimientoCajaTipoEnum>(tipo, out var tipoEnum))
            query = query.Where(x => x.Tipo == tipoEnum);

        if (sucursalId.HasValue)
            query = query.Where(x => x.Caja.SucursalId == sucursalId);

        return await query.ProjectTo<MovimientosCajaViewModel>(_mapper.ConfigurationProvider)
                    .ToListAsync();
    }

    public async Task<DtResult<MovimientosCajaQuerys>> GetAllQueryMovimientosAsync(DtParameters? dtParameters = null,
                                                                                   string? fechaDesde = null,
                                                                                   string? fechaHasta = null,
                                                                                   Guid? cajaId = null,
                                                                                   string? tipo = null,
                                                                                   Guid? sucursalId = null)
    {
        var query = _movimientosCajasRepositorio.GetQueryable();

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (cajaId.HasValue)
            query = query.Where(x => x.CajaId == cajaId);

        if (!string.IsNullOrEmpty(tipo) && Enum.TryParse<MovimientoCajaTipoEnum>(tipo, out var tipoEnum))
            query = query.Where(x => x.Tipo == tipoEnum);

        if (sucursalId.HasValue)
            query = query.Where(x => x.Caja.SucursalId == sucursalId);

        return query.ProjectTo<MovimientosCajaQuerys>(_mapper.ConfigurationProvider)
                    .AplicarFiltroGenerico(dtParameters);
    }

    public async Task<ValidationResult<RegistrarMovimientoResponse>> AddAsync(RegistrarMovimientoRequest request)
    {
        var validacion = await _Movimientovalidator.ValidateAsync(request);

        if (!validacion.IsValid)
        {
            return new ValidationResult<RegistrarMovimientoResponse>()
            {
                Errors = validacion.Errors
            };
        }

        Enum.TryParse<MovimientoCajaTipoEnum>(request.Tipo, out var tipo);
        MovimientosCajas nuevoMovimiento = new()
        {
            Id = Guid.NewGuid(),
            CajaId = _sessionServicios.ObtenerCajaId(),
            UsuarioId = _sessionServicios.ObtenerUserId(),
            Tipo = tipo,
            Monto = request.Monto,
            Concepto = request.Concepto.Trim(),
            Fecha = DateTime.UtcNow
        };

        var resultado = await _movimientosCajasRepositorio.AddAsync(nuevoMovimiento);

        if (!resultado.IsValid)
        {
            return new ValidationResult<RegistrarMovimientoResponse>()
            {
                Errors = validacion.Errors
            };
        }

        var tipoTexto = tipo == MovimientoCajaTipoEnum.Entrada ? "Entrada" : "Salida";

        return new ValidationResult<RegistrarMovimientoResponse>
        {
            Data = new()
            {
                Exito = true,
                Mensaje = $"{tipoTexto} registrada correctamente.",
                Tipo = tipoTexto,
                Monto = request.Monto
            }
        };
    }


    #endregion

    #region SIN FILTROS

    public async Task<CajasViewModel?> GetByIdAsyncWithOutFilter(Guid id)
    {
        var entidad = await _cajasRepositorio
                            .GetQueryableIgnoreFilter()
                            .FirstOrDefaultAsync(x => x.Id == id);

        return _mapper.Map<CajasViewModel>(entidad);

    }
  



    #endregion
}
