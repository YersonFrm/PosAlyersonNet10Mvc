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
using PosAyG.Share.Ventas.Cotizaciones;

namespace PosAyG.Aplicacion.Servicios;

public class CotizacionesApp : BaseValidationAplicacion, ICotizacionesApp
{
    private readonly ICotizacionesRepositorio _cotizacionesRepositorio;
    private readonly ISessionServicios _sessionServicios;
    private readonly IValidator<CotizacionesViewModel> _validator;
    private readonly IMapper _mapper;

    public CotizacionesApp(ICotizacionesRepositorio cotizacionesRepositorio,
                           ISessionServicios sessionServicios,
                           IMapper mapper,
                           IValidator<CotizacionesViewModel> validator)
    {
        _cotizacionesRepositorio = cotizacionesRepositorio;
        _sessionServicios = sessionServicios;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<DtResult<CotizacionesQuerys>> GetAllQueryAsync(DtParameters dtParameters, Guid? sucursalId = null) =>
        _cotizacionesRepositorio.GetQueryable()
        .ProjectTo<CotizacionesQuerys>(_mapper.ConfigurationProvider)
        .AplicarFiltroGenerico(dtParameters);

    public async Task<IEnumerable<CotizacionesViewModel>> GetAllAsync() =>
        await _cotizacionesRepositorio.GetQueryable()
              .ProjectTo<CotizacionesViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<IEnumerable<CotizacionesViewModel>> GetAllAceptadaBySucursalIdAsync(Guid sucursalId) =>
        await _cotizacionesRepositorio.GetQueryable()
              .Where(x => x.Estado == CotizacionesEstadoEnum.Aceptada)
              .ProjectTo<CotizacionesViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<CotizacionesViewModel?> GetByIdAsync(Guid Id)
    {
        var entidad = await _cotizacionesRepositorio.GetByIdAsync(Id);
        return _mapper.Map<CotizacionesViewModel>(entidad);
    }

    public async Task<ValidationResult> AddAsync(CotizacionesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Cotizaciones>(viewModel);

            entidad.Detalles = _mapper.Map(viewModel.Detalles, entidad.Detalles);

            entidad.Id = Guid.NewGuid();
            entidad.Folio = await GenerarFolioAsync();
            entidad.VendedorId = _sessionServicios.ObtenerUserId();
            entidad.FechaEmision = DateTime.Now;
            entidad.Estado = CotizacionesEstadoEnum.Pendiente;

            var subTotalCotizacion = entidad.Detalles.Sum(x => x.SubTotal);
            var totalImpuestoCotizacion = entidad.Detalles.Sum(x => x.MontoItbis);

            entidad.SubTotal = subTotalCotizacion;
            entidad.Total = subTotalCotizacion + totalImpuestoCotizacion;
            entidad.Impuesto = totalImpuestoCotizacion;

            var resultado = await _cotizacionesRepositorio.AddAsync(entidad);

            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(CotizacionesViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Cotizaciones>(viewModel);
            var resultado = await _cotizacionesRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> CambioEstadoAsync(Guid Id, string nuevoEstado)
    {
        return await EjecutarAsync(async (validar) =>
        {
            var entidad = await _cotizacionesRepositorio.GetByIdAsync(Id);

            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Cotización", "Cotización no encontrada."));
                return;
            }

            if (entidad.Estado == CotizacionesEstadoEnum.Convertida)
            {
                validar.Errors.Add(new ValidationFailure("Cotización",
                    "No se puede cambiar el estado de una cotización ya convertida a venta."));
                return;
            }

            if (!Enum.TryParse<CotizacionesEstadoEnum>(nuevoEstado, out var estadoEnum))
            {
                validar.Errors.Add(new ValidationFailure("Cotización", "Estado inválido."));
                return;
            }

            entidad.Estado = estadoEnum;
            var resultado = await _cotizacionesRepositorio.UpdateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult<Guid>> ConvertirAVentaByCotizacionIdAsync(Guid Id)
    {
        return await EjecutarAsync<Guid>(async (validar) =>
        {
            var esSuperAdmin = _sessionServicios.IsSuperAdmin;
            var tienePermiso = _sessionServicios.TienePermisoEspecial("convertir_cotizaciones");

            if (!esSuperAdmin && !tienePermiso)
            {
                validar.Errors.Add(new ValidationFailure("Permiso",
                    "No tienes permiso para convertir cotizaciones a venta."));
                return;
            }

            var cotizacion = await _cotizacionesRepositorio.GetByIdAsync(Id);

            if (cotizacion == null)
            {
                validar.Errors.Add(new ValidationFailure("Id", "Cotización no encontrada."));
                return;
            }

            if (cotizacion.Estado == CotizacionesEstadoEnum.Convertida)
            {
                validar.Errors.Add(new ValidationFailure("Estado",
                    "Esta cotización ya fue convertida a venta."));
                return;
            }

            if (cotizacion.Estado == CotizacionesEstadoEnum.Vencida ||
                cotizacion.FechaVencimiento < DateTime.Now)
            {
                validar.Errors.Add(new ValidationFailure("Estado",
                    "No se puede convertir una cotización vencida."));
                return;
            }

            // ← Toda la lógica EF vive en el servicio, App solo valida y delega
            await _cotizacionesRepositorio.ConvertirATransaccionAsync(cotizacion,
                                                                      _sessionServicios.ObtenerUserId(),
                                                                      _sessionServicios.ObtenerCajaId());

            foreach (var error in validar.Errors)
                validar.Errors.Add(error);
        });
    }


    // Metodos privados
    public async Task<string> GenerarFolioAsync()
    {
        var anio = DateTime.Now.Year;
        var prefijo = $"COT-{anio}-";

        var ultimoFolio = await _cotizacionesRepositorio.GetQueryable()
                                .Where(x => x.Folio.StartsWith(prefijo))
                                .OrderByDescending(x => x.Folio)
                                .Select(x => x.Folio)
                                .FirstOrDefaultAsync();

        int siguienteNumero = 1;

        if (!string.IsNullOrEmpty(ultimoFolio))
        {
            var partes = ultimoFolio.Split('-');
            if (partes.Length == 3 && int.TryParse(partes[2], out var numero))
                siguienteNumero = numero + 1;
        }

        return $"{prefijo}{siguienteNumero:D5}";
    }

}
