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
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class ProductosApp : BaseAplicacion, IProductosApp
{
    private readonly IProductosSucursalesRepositorio _productoRepositorio;
    private readonly IProductosSucursalesRepositorio _productosSucursalesRepositorio;
    private readonly IDescuentosApp _descuentosApp;
    private readonly IMapper _mapper;
    private readonly IValidator<ProductosViewModel> _validator;

    public ProductosApp(IProductosSucursalesRepositorio productoRepositorio,
                        IDescuentosApp descuentosApp,
                        IMapper mapper,
                        IValidator<ProductosViewModel> validator,
                        IProductosSucursalesRepositorio productosSucursalesRepositorio)
    {
        _productoRepositorio = productoRepositorio;
        _descuentosApp = descuentosApp;
        _mapper = mapper;
        _validator = validator;
        _productosSucursalesRepositorio = productosSucursalesRepositorio;
    }

    #region PRODUCTOS

    public async Task<IEnumerable<ProductosViewModel>> GetAllProductoAsync() =>
        _productoRepositorio
        .GetQueryable()
        .ProjectTo<ProductosViewModel>(_mapper.ConfigurationProvider);

    public async Task<ProductosViewModel?> GetProductoByIdAsync(Guid id)
    {
        var entidad = await _productoRepositorio.GetByIdAsync(id);
        return _mapper.Map<ProductosViewModel>(entidad);
    }

    #endregion

    #region PRODUCTOS_SUCURSALES

    public async Task<DtResult<ProductoSucursalesQuerys>> GetAllQueryProductoSucursaleAsync(DtParameters dtParameters, Guid? sucursalId = null) =>
             _productosSucursalesRepositorio
             .GetQueryable(sucursalId)
             .ProjectTo<ProductoSucursalesQuerys>(_mapper.ConfigurationProvider)
             .AplicarFiltroGenerico(dtParameters);

    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetAllProductoSucursaleAsync() =>
        await _productosSucursalesRepositorio
             .GetQueryable()
             .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
             .ToListAsync();
    
    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetProductosSucursaleBySucursalId(Guid? Id = null) =>
        await _productosSucursalesRepositorio
              .GetQueryable(Id)
              .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetAllProductoSucursaleActiveAsync() =>
         await _productosSucursalesRepositorio
            .GetQueryable()
            .Where(x => x.Estado)
            .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();

    public async Task<List<ProductoSucursalesViewModel>> GetListProductoSucursaleByProductoId(Guid Id) =>
        await _productosSucursalesRepositorio
              .GetQueryable()
              .Where(x => x.ProductoId == Id)
              .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();

    public async Task<ProductoSucursalesViewModel?> GetProductoSucursaleByProductoSucursalId(Guid Id) =>
        await _productosSucursalesRepositorio
              .GetQueryable()
              .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
              .FirstOrDefaultAsync(x => x.Id == Id);

    public async Task<ProductoSucursalesViewModel?> GetProductoSucursaleById(Guid Id) =>
        await _productosSucursalesRepositorio
              .GetQueryable()
              .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
              .FirstOrDefaultAsync(x => x.Id == Id);

    #endregion

    #region PRODUCTOS_VENTAS

    public async Task<IEnumerable<ProductosVentasViewModel>> BuscarProductosVentasAsync(string param, Guid? categoriaId = null)
    {
        var query = _productosSucursalesRepositorio.GetQueryable();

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
        var descuentosdb = await _descuentosApp.GetDescuentosActivos();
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
            prod.PorcentajeDescuento = descuento?.Tipo == TipoDescuentoEnum.Porcentaje.ToString() ? descuento.Valor : (decimal?)null;
        }

        return productos;
    }

    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetProductosBajosStock(Guid? sucursalId = null)
    {
        var query = _productosSucursalesRepositorio.GetQueryable(sucursalId);
        var queryMapper = query.Where(x => x.StockActual <= x.StockMinimo && x.Estado)
                               .OrderBy(x => x.StockActual);

        return _mapper.Map<IEnumerable<ProductoSucursalesViewModel>>(queryMapper);
    }

    public async Task<ProductoSucursalesViewModel?> GetByCodigoBarra(string param)
    {
        var query = _productosSucursalesRepositorio.GetQueryable();
        var productoxBarra = query.FirstOrDefault(x => x.Producto!.CodigoBarras == param);
        return _mapper.Map<ProductoSucursalesViewModel>(productoxBarra);
    }

    #endregion


    //GLOBAL PRODUCTO/PRODUCTOSUCURSAL
    public async Task<ValidationResult> AddAsync(ProductosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Productos>(viewModel);
            var resultado = await _productosSucursalesRepositorio.AddAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> UpdateAsync(ProductosViewModel viewModel)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Productos>(viewModel);
            entidad.ProductoSucursales = _mapper.Map<List<ProductoSucursales>>(viewModel.SucursalesProducto);

            var resultado = await _productosSucursalesRepositorio.UpdateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }
        
    public async Task<ValidationResult> InactivateProductoAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.InactivateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> DeleteProductoAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> InactivateProductoSucursalAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.InactivateAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task<ValidationResult> DeleteProductoSucursalAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productoRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productoRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }


}
