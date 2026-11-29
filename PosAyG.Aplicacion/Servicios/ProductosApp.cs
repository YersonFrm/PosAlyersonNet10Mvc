using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys.Inventario;
using PosAyG.Share.Ventas.Ventas;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class ProductosApp : BaseValidationAplicacion, IProductosApp
{
    private readonly IProductosRepositorio _productoRepositorio;
    private readonly IProductoImagenesRepositorio _productoImagenesRepositorio;
    private readonly IProductosSucursalesRepositorio _productosSucursalesRepositorio;
    private readonly IArchivoServicios _archivoServicios;
    private readonly IDescuentosApp _descuentosApp;
    private readonly IMapper _mapper;
    private readonly IValidator<ProductosViewModel> _validator;
    private const int MAX_IMAGENES = 5;
    private const string ENTIDAD_IMAGENES = "Productos";

    public ProductosApp(IProductosRepositorio productoRepositorio,
                        IDescuentosApp descuentosApp,
                        IMapper mapper,
                        IValidator<ProductosViewModel> validator,
                        IProductosSucursalesRepositorio productosSucursalesRepositorio,
                        IProductoImagenesRepositorio productoImagenesRepositorio,
                        IArchivoServicios archivoServicios)
    {
        _productoRepositorio = productoRepositorio;
        _descuentosApp = descuentosApp;
        _mapper = mapper;
        _validator = validator;
        _productosSucursalesRepositorio = productosSucursalesRepositorio;
        _productoImagenesRepositorio = productoImagenesRepositorio;
        _archivoServicios = archivoServicios;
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

    #region PRODUCTOS_IMAGENES

    private async Task<List<Guid?>> AddProductoImagenesAsync(Guid productoId, List<IFormFile> imagenes, int ordenInicial)
    {
        var ids = new List<Guid?>();

        for (int i = 0; i < imagenes.Count; i++)
        {
            var resultadoArchivo = await _archivoServicios.AddAsync(imagenes[i], ENTIDAD_IMAGENES, productoId);

            if (!resultadoArchivo.IsValid) { ids.Add(null); continue; }

            //if (!resultadoArchivo.IsValid)
            //    continue; // ← si una imagen falla, se omite esa (no tumba las demás)

            var id = Guid.NewGuid();
            await _productoImagenesRepositorio.AddAsync(new ProductoImagenes
            {
                Id = id,
                ProductoId = productoId,
                RutaRelativa = resultadoArchivo.Data!,
                Orden = ordenInicial + i,
                CreadoEn = DateTime.Now
            });
            ids.Add(id);
        }

        return ids;
    }

    public async Task<bool> TieneImagenPrincipalAsync(Guid productoId) => 
        await _productoImagenesRepositorio.GetAllAsync()
                                          .AnyAsync(x => x.ProductoId == productoId && x.EsPrincipal);

    public async Task<ValidationResult> DeleteProductoImagenesAsync(Guid id)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (id == Guid.Empty)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productoImagenesRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El registro no existe."));
                return;
            }
            var resultado = await _productoImagenesRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

    public async Task EstablecerPrincipalAsync(Guid productoId, Guid imagenId)
    {
        var imagenes = await _productoImagenesRepositorio.GetAllAsync()
            .Where(x => x.ProductoId == productoId)
            .ToListAsync();

        if (!imagenes.Any(x => x.Id == imagenId)) return;   // un id ajeno no debe dejar al producto sin principal

        foreach (var img in imagenes)
        {
            if (img.Id == imagenId)
            {
                img.EsPrincipal = true;
            }
            else
            {
                img.EsPrincipal = false;
            }
        }   

        await _productoImagenesRepositorio.UpdateAsync(imagenes);
    }


    // METODOS PRIVADOS
    private async Task<int> CountProductoImagenAsyncByProductoId(Guid productoId) =>
        await _productoImagenesRepositorio.GetAllAsync()
                                          .Where(x => x.ProductoId == productoId)
                                          .CountAsync();

    private async Task<IEnumerable<ProductoImagenes>> ProductoImagenAsyncByProductoId(Guid productoId) =>
        _productoImagenesRepositorio.GetAllAsync()
                                    .Where(x => x.ProductoId == productoId);

    #endregion


    //GLOBAL PRODUCTO/PRODUCTOSUCURSAL
    public async Task<IEnumerable<ProductoBuscadoViewModel>> BuscarAsync(BuscarProductosFiltro f, bool incluirCosto)
    {
        //if (f.SucursalId.HasValue && !_session.PuedeAccederASucursal(f.SucursalId.Value))
        //    return Enumerable.Empty<ProductoBuscadoViewModel>();

        var query = _productosSucursalesRepositorio.GetQueryable(f.SucursalId)
            .Where(p => p.Estado && p.Producto!.Estado);

        if (f.SoloConStock) query = query.Where(p => p.StockActual > 0);

        if (!string.IsNullOrWhiteSpace(f.Param))
        {
            var q = f.Param.Trim().ToLower();
            query = query.Where(p => p.Producto!.Nombre.ToLower().Contains(q)
                                  || p.Producto.CodigoBarras.Contains(q));
        }

        if (f.CategoriaId is { } cat && cat != Guid.Empty)
            query = query.Where(p => p.Producto!.CategoriaId == cat);

        var ahora = DateTime.Now;
        var limite = f.CategoriaId.HasValue ? 100 : 20;

        var filas = await query
            .OrderBy(p => p.Producto!.Nombre)
            .Take(limite)
            .Select(p => new
            {
                p.Id,
                p.ProductoId,
                p.Producto!.Nombre,
                p.Producto.CodigoBarras,
                p.StockActual,
                p.Producto.Itbis,
                PrecioOriginal = p.Producto.PrecioVenta,
                p.Producto.PrecioCompra,

                ImagenPrincipal = p.Producto.Imagenes
                    .OrderByDescending(i => i.EsPrincipal).ThenBy(i => i.Orden)
                    .Select(i => i.RutaRelativa).FirstOrDefault(),

                DescuentoPrecio = p.Descuentos!
                    .Where(d => d.Estado && d.FechaExpiracion > ahora)
                    .Select(d => (decimal?)d.PrecioConDescuento).FirstOrDefault(),
                DescuentoTipo = p.Descuentos!
                    .Where(d => d.Estado && d.FechaExpiracion > ahora)
                    .Select(d => (TipoDescuentoEnum?)d.Tipo).FirstOrDefault(),
                DescuentoValor = p.Descuentos!
                    .Where(d => d.Estado && d.FechaExpiracion > ahora)
                    .Select(d => (decimal?)d.Valor).FirstOrDefault()
            })
            .ToListAsync();

        return filas.Select(x => new ProductoBuscadoViewModel
        {
            Id = x.Id,
            ProductoId = x.ProductoId,
            Nombre = x.Nombre,
            CodigoBarras = x.CodigoBarras,
            StockActual = x.StockActual,
            Itbis = x.Itbis,
            PrecioOriginal = x.PrecioOriginal,
            PrecioVenta = x.DescuentoPrecio ?? x.PrecioOriginal,
            TieneDescuento = x.DescuentoPrecio.HasValue,
            PorcentajeDescuento = x.DescuentoTipo == TipoDescuentoEnum.Porcentaje ? x.DescuentoValor : null,
            PrecioCompra = incluirCosto ? x.PrecioCompra : null,
            ImagenPrincipal = x.ImagenPrincipal
        }).ToList();
    }
    
    public async Task<ValidationResult> AddAsync(ProductosViewModel viewModel, List<IFormFile>? imagenesNuevas)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            var entidad = _mapper.Map<Productos>(viewModel);

            entidad.ProductoSucursales = _mapper.Map(
                viewModel.SucursalesProducto!.Where(x => x.Estado), 
                entidad.ProductoSucursales);

            imagenesNuevas ??= new List<IFormFile>();

            // ← Producto nuevo: 0 existentes + nuevas no puede superar el máximo
            if (imagenesNuevas.Count > MAX_IMAGENES)
            {
                validar.Errors.Add(new ValidationFailure("Imagenes",
                    $"No puede subir más de {MAX_IMAGENES} imágenes."));
                return;
            }


            // Antes de crear el producto: si falla, no queda un producto a medias
            if (imagenesNuevas.Count > 1 && !IndicePrincipalValido(viewModel, imagenesNuevas.Count))
            {
                validar.Errors.Add(new ValidationFailure("Imagenes", "Debes elegir la imagen principal."));
                return;
            }

            var resultado = await _productosSucursalesRepositorio.AddAsync(entidad);
            
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);

            if (validar.IsValid && imagenesNuevas.Any())
            {
                var ids = await AddProductoImagenesAsync(resultado.Data, imagenesNuevas, 0);
                await AplicarPrincipalAsync(entidad.Id, viewModel, ids);
            }
        });
    }

    public async Task<ValidationResult> UpdateAsync(ProductosViewModel viewModel, List<IFormFile>? imagenesNuevas)
    {
        return await EjecutarAsync(viewModel, _validator, async (validar) =>
        {
            imagenesNuevas ??= new List<IFormFile>();

            var cantidadExistente = await ProductoImagenAsyncByProductoId(viewModel.Id);

            // ← Validación dura: existentes + nuevas no puede superar el máximo
            if (cantidadExistente.Count() + imagenesNuevas.Count > MAX_IMAGENES)
            {
                validar.Errors.Add(new ValidationFailure("Imagenes",
                    $"El producto ya tiene {cantidadExistente.Count()} imagen(es). " +
                    $"Puede agregar máximo {MAX_IMAGENES - cantidadExistente.Count()} más."));
                return;
            }

            var total = cantidadExistente.Count() + imagenesNuevas.Count;

            if (total > 1)
            {
                var eligioExistente = viewModel.ImagenPrincipalId.HasValue
                                    && cantidadExistente.Any(x => x.Id == viewModel.ImagenPrincipalId);
                var yaTienePrincipal = cantidadExistente.Any(x => x.EsPrincipal);

                if (!IndicePrincipalValido(viewModel, imagenesNuevas.Count) && !eligioExistente && !yaTienePrincipal)
                {
                    validar.Errors.Add(new ValidationFailure("Imagenes", "Debes elegir la imagen principal."));
                    return;
                }
            }

            var entidad = _mapper.Map<Productos>(viewModel);

            entidad.ProductoSucursales = _mapper.Map(
                            viewModel.SucursalesProducto!.Where(x => x.Estado),
                            entidad.ProductoSucursales);

            var resultado = await _productosSucursalesRepositorio.UpdateAsync(entidad);

            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);

            if (!validar.IsValid) return;

            var siguienteOrden = cantidadExistente.Any() ? cantidadExistente.Max(x => x.Orden) + 1 : 0;

            var idsNuevos = imagenesNuevas.Any()
                ? await AddProductoImagenesAsync(viewModel.Id, imagenesNuevas, siguienteOrden)
                : new List<Guid?>();

            // Siempre, aunque no haya fotos nuevas: la principal pudo haber cambiado
            await AplicarPrincipalAsync(viewModel.Id, viewModel, idsNuevos);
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
            var entidad = await _productosSucursalesRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El registro no existe."));
                return;
            }
            var resultado = await _productosSucursalesRepositorio.InactivateAsync(entidad);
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
            var entidad = await _productosSucursalesRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "El registro no existe."));
                return;
            }
            var resultado = await _productosSucursalesRepositorio.DeleteAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Producto", "El registro no existe."));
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
                validar.Errors.Add(new ValidationFailure("Producto", "El registro no existe."));
                return;
            }
            var resultado = await _productoRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }


    // METODOS PRIVADOS
    private static bool IndicePrincipalValido(ProductosViewModel vm, int nuevas) => 
        vm.ImagenPrincipalIndice is int i && i >= 0 && i < nuevas;

    private async Task AplicarPrincipalAsync(Guid productoId, ProductosViewModel vm, List<Guid?> idsNuevos)
    {
        Guid? elegida = null;

        if (vm.ImagenPrincipalIndice is int i && i >= 0 && i < idsNuevos.Count)
            elegida = idsNuevos[i];                    // null si esa imagen falló al guardarse
        else if (vm.ImagenPrincipalId.HasValue)
            elegida = vm.ImagenPrincipalId;

        if (elegida == null)
        {
            // Respaldo: conservar la actual; si no hay, la de menor Orden
            var imagenes = (await ProductoImagenAsyncByProductoId(productoId)).ToList();
            if (imagenes.Any(x => x.EsPrincipal)) return;
            elegida = imagenes.OrderBy(x => x.Orden).FirstOrDefault()?.Id;
        }

        if (elegida.HasValue)
            await EstablecerPrincipalAsync(productoId, elegida.Value);
    }

}
