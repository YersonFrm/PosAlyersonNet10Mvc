using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Dominio.Request.Sucursal;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Servicios;

public class SucursalesApp : BaseValidationAplicacion, ISucursalesApp
{
    private readonly ISucursalesRepositorio _sucursalesRepositorio;
    private readonly ISessionServicios _sessionServicios;
    private readonly ICajasRepositorio _cajasRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<SucursalesViewModel> _validator;

    public SucursalesApp(ISucursalesRepositorio sucursalesRepositorio,
                         IMapper mapper,
                         IValidator<SucursalesViewModel> validator,
                         ISessionServicios sessionServicios,
                         ICajasRepositorio cajasRepositorio)
    {
        _sucursalesRepositorio = sucursalesRepositorio;
        _mapper = mapper;
        _validator = validator;
        _sessionServicios = sessionServicios;
        _cajasRepositorio = cajasRepositorio;
    }

    public async Task<IEnumerable<SucursalesViewModel>> GetAllAsync(bool sinFiltro = false)
    {
        var entidades = await _sucursalesRepositorio.GetQueryable(sinFiltro);
        return _mapper.Map<IEnumerable<SucursalesViewModel>>(entidades);
    }

    public async Task<DtResult<SucursalesQuerys>> GetAllQueryAsync(DtParameters dtParameters)
    {
        var query = await _sucursalesRepositorio.GetQueryable();
        var queryFilter = query.ProjectTo<SucursalesQuerys>(_mapper.ConfigurationProvider);
        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }

    public async Task<SucursalesViewModel?> GetByIdAsync(Guid? id = null)
    {
        var sucursalId = id ?? _sessionServicios.ObtenerSucursalId();
        var entidad = await _sucursalesRepositorio.GetByIdAsync(sucursalId);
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
            var existente = await _sucursalesRepositorio.GetByIdAsync(viewModel.Id);

            if (existente == null)
            {
                validar.Errors.Add(new ValidationFailure("Id",
                    "Sucursal no encontrada."));
                return;
            }

            var entidad = _mapper.Map(viewModel, existente);

            entidad.ActualizadoEn = DateTime.Now;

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



    public async Task<ValidationResult<SucursalActivaResultado>> ActivarSucursalAsync(Guid sucursalId)
    {
        return await EjecutarAsync<SucursalActivaResultado>(async r =>
        {
            var asignadas = _sessionServicios.ObtenerSucursalesDisponibles();

            // El id llega del cliente: debe estar entre las asignadas
            if (sucursalId == Guid.Empty || !asignadas.Contains(sucursalId))
            {
                r.Errors.Add(new ValidationFailure("Sucursal", "No tienes acceso a la sucursal seleccionada."));
                return;
            }

            // 1) La activa PRIMERO: las consultas siguientes pasan por el filtro global
            _sessionServicios.AgregarClaimsSession("SucursalActiva", sucursalId);

            // 2) Nombres para el menú: todas las asignadas si gestiona varias, si no solo la activa
            var catalogo = (await _sucursalesRepositorio.GetQueryable()).ToList();

            var nombres = catalogo
                .Where(s => _sessionServicios.PuedeGestionarSucursales ? asignadas.Contains(s.Id) : s.Id == sucursalId)
                .Select(s => s.Nombre ?? "SIN SUCURSAL")
                .ToList();

            _sessionServicios.AgregarClaimsSession("NombreSucursal", nombres);

            // 3) ¿Vendedor? Su caja debe pertenecer a la sucursal elegida.
            //    Se escribe SIEMPRE (true o false): al cambiar de sucursal no puede quedar el valor anterior.
            var esVendedor = false;
            var cajaId = _sessionServicios.ObtenerCajaId();

            if (cajaId != Guid.Empty)
            {
                var caja = await _cajasRepositorio.GetByIdAsync(cajaId);
                esVendedor = caja != null && caja.SucursalId == sucursalId;
            }

            _sessionServicios.AgregarClaimsSession("IsVendedor", esVendedor);

            r.Data = new SucursalActivaResultado { EsVendedor = esVendedor };
        });
    }
}
