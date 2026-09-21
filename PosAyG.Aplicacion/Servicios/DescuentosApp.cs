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
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.Ventas.Ventas;

namespace PosAyG.Aplicacion.Servicios;

public class DescuentosApp : BaseAplicacion, IDescuentosApp
{
    private readonly IDescuentosRepositorio _descuentosRepositorio;
    private readonly IProductosSucursalesRepositorio _productosSucursalesRepositorio;
    private readonly IMapper _mapper;
    private readonly IValidator<DescuentosViewModel> _validator;
    private readonly IValidator<DescuentoMasivoViewModel> _validatorMasivos;

    public DescuentosApp(IDescuentosRepositorio descuentosServicios,
                         IMapper mapper,
                         IValidator<DescuentosViewModel> validator,
                         IProductosSucursalesRepositorio productosSucursalesRepositorio,
                         IValidator<DescuentoMasivoViewModel> validatorMasivos)
    {
        _descuentosRepositorio = descuentosServicios;
        _mapper = mapper;
        _validator = validator;
        _productosSucursalesRepositorio = productosSucursalesRepositorio;
        _validatorMasivos = validatorMasivos;
    }
    public async Task<IEnumerable<DescuentosViewModel>> GetAllAsync() => 
        await _descuentosRepositorio.GetQueryable()
              .ProjectTo<DescuentosViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();
    public async Task<DtResult<DescuentosQuerys>> GetAllQueryAsync(DtParameters? dtParameters = null,
                                                                   string? fechaDesde = null,
                                                                   string? fechaHasta = null,
                                                                   Guid? sucursalId = null)
    {
        var query = _descuentosRepositorio.GetQueryable(sucursalId);

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.FechaExpiracion >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.FechaExpiracion <= hasta.AddDays(1).AddSeconds(-1));

        var queryFilter = query.ProjectTo<DescuentosQuerys>(_mapper.ConfigurationProvider);

        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }
    public async Task<DescuentosViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _descuentosRepositorio.GetByIdAsync(id);
        return _mapper.Map<DescuentosViewModel>(entidad);
    }
    public async Task<IEnumerable<DescuentosViewModel>> GetDescuentosActivos() =>
        await _descuentosRepositorio.GetQueryable()
             .Where(x => x.Estado)
             .ProjectTo<DescuentosViewModel>(_mapper.ConfigurationProvider)
             .ToListAsync();    

    public async Task<ValidationResult> AddAsync(DescuentosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {           
            var entidad = _mapper.Map<Descuentos>(viewModel);
            var resultado = await _descuentosRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> AddMasivosAsync(DescuentoMasivoViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validatorMasivos, async (validar) =>
        {
            var listModel = new List<Descuentos>();

            foreach (var psId in viewModel.ProductoSucursalIds)
            {
                // Saltar si ya tiene descuento activo
                if (await _descuentosRepositorio
                          .GetQueryable()
                          .AnyAsync(x =>x.ProductoSucursalId == psId && x.Estado))
                           continue;

                var productoSucursal = await _productosSucursalesRepositorio.GetByIdAsync(psId);

                if (productoSucursal == null || productoSucursal.Producto == null) continue;

                var tipo = Enum.Parse<TipoDescuentoEnum>(viewModel.Tipo);
                var precioConDescuento = tipo == TipoDescuentoEnum.Porcentaje
                    ? productoSucursal.Producto.PrecioVenta - (productoSucursal.Producto.PrecioVenta * viewModel.Valor / 100)
                    : productoSucursal.Producto.PrecioVenta - viewModel.Valor;

                listModel.Add(new()
                {
                    Id = Guid.NewGuid(),
                    ProductoSucursalId = psId,
                    Tipo = tipo,
                    Valor = viewModel.Valor,
                    PrecioConDescuento = precioConDescuento,
                    FechaExpiracion = viewModel.FechaExpiracion,
                    Estado = true,
                    CreadoEn = DateTime.Now
                });

            }

            var entidad = _mapper.Map<List<Descuentos>>(listModel);
            var resultado = await _descuentosRepositorio.AddAMasivosync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
    public async Task<ValidationResult> UpdateAsync(DescuentosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = await _descuentosRepositorio.GetByIdAsync(viewModel.Id);

            if (entidad == null)
            {
                validar.Errors.Add(new("Descuento", "El registro no existe"));
                return;
            }

            entidad = _mapper.Map(viewModel, entidad);

            var resultado = await _descuentosRepositorio.UpdateAsync(entidad);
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
            var entidad = await _descuentosRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _descuentosRepositorio.InactivateAsync(entidad);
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
            var entidad = await _descuentosRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _descuentosRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

}
