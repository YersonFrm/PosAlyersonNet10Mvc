using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class ProductosApp : BaseAplicacion, IProductosApp
{
    private readonly IProductoRepositorio _productoRepositorio;
    private readonly IDescuentosApp _descuentosApp;
    private readonly IMapper _mapper;
    private readonly IValidator<ProductosViewModel> _validator;

    public ProductosApp(IProductoRepositorio productoRepositorio,
                        IDescuentosApp descuentosApp,
                        IMapper mapper,
                        IValidator<ProductosViewModel> validator)
    {
        _productoRepositorio = productoRepositorio;
        _descuentosApp = descuentosApp;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<IEnumerable<ProductosViewModel>> GetAllAsync()
    {
        var entidades = _productoRepositorio.GetQueryable();
        return _mapper.Map<IEnumerable<ProductosViewModel>>(entidades);
    }

    public async Task<DtResult<ProductoSucursalesQuerys>> GetAllQueryAsync(DtParameters dtParameters, Guid? sucursalId)
    {
        var query = _productoRepositorio.GetQueryable(sucursalId);
        var queryFilter = query.ProjectTo<ProductoSucursalesQuerys>(_mapper.ConfigurationProvider);
        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }

    public async Task<ProductosViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _productoRepositorio.GetByIdAsync(id);
        return _mapper.Map<ProductosViewModel>(entidad);
    }

    public async Task<IEnumerable<ProductosVentasViewModel>> BuscarProductosVentas(string param, Guid? categoriaId = null)
    {
        var query = _productoRepositorio.GetQueryable();

        query = query.Where(p => p.Estado && p.StockActual > 0);

        if (!string.IsNullOrEmpty(param))
        {
            query = query.Where(p =>
                p.Producto!.Nombre.ToLower().Contains(param) ||
                p.Producto.CodigoBarras.Contains(param));
        }

        if (categoriaId.HasValue && categoriaId.Value != Guid.Empty)
        {
            query = query.Where(p => p.Producto!.CategoriaId == categoriaId.Value);
        }

        //APLICAR DESCUENTOS
        var descuentosdb = await _descuentosApp.ObtenerDescuentosActivos();
        var productos = _mapper.Map<IEnumerable<ProductosVentasViewModel>>(query);

        foreach (var prod in productos)
        {
            var descuento = descuentosdb.FirstOrDefault(d => d.ProductoSucursalId == prod.Id);
            var precioFinal = descuento != null ? descuento.PrecioConDescuento : prod.PrecioVenta;

            // ITBIS se calcula sobre precio con descuento
            var montoItbis = precioFinal * (prod.Itbis / 100);

            //Modificamos
            prod.PrecioVenta = precioFinal;
            prod.TieneDescuento = descuento != null;
            prod.PorcentajeDescuento = descuento?.Tipo == TipoDescuentoEnum.Porcentaje ? descuento.Valor : (decimal?)null;
        }

        return productos;
    }

    public async Task<IEnumerable<ProductoSucursalesViewModel>> ProductosBajosStock(Guid? sucursalId = null)
    {
        var query = _productoRepositorio.GetQueryable(sucursalId);
        var queryMapper = query.Where(x => x.StockActual <= x.StockMinimo && x.Estado)
                               .OrderBy(x => x.StockActual);

        return _mapper.Map<IEnumerable<ProductoSucursalesViewModel>>(queryMapper);
    }

    public async Task<ProductoSucursalesViewModel?> PorCodigoBarra(string param)
    {
        var query = _productoRepositorio.GetQueryable();
        var productoxBarra = query.FirstOrDefault(x => x.Producto!.CodigoBarras == param);
        return _mapper.Map<ProductoSucursalesViewModel>(productoxBarra);
    }
    
    public async Task<ValidationResult> AddAsync(ProductosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Productos>(viewModel);
            var resultado = await _productoRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(ProductosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Productos>(viewModel);
            var resultado = await _productoRepositorio.UpdateAsync(entidad);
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
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.InactivateAsync(entidad);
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
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Compania", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
}
