using AutoMapper;
using AutoMapper.QueryableExtensions;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Aplicacion.Servicios;

public class ProductoSucursalesApp : BaseValidationAplicacion, IProductoSucursalesApp
{
    private readonly IProductosSucursalesRepositorio _productosSucursalesRepositorio;
    private readonly IMapper _mapper;

    public ProductoSucursalesApp(IProductosSucursalesRepositorio productosSucursalesRepositorio, IMapper mapper)
    {
        _productosSucursalesRepositorio = productosSucursalesRepositorio;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetAllAsync() =>
        _productosSucursalesRepositorio
        .GetQueryable()
        .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider);


    public async Task<List<ProductoSucursalesViewModel>> GetListByProductoId(Guid Id) =>
        await _productosSucursalesRepositorio
              .GetQueryable()
              .Where(x => x.ProductoId == Id && x.Estado)
              .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider)
              .ToListAsync();


    public async Task<IEnumerable<ProductoSucursalesViewModel>> GetBySucursalId(Guid Id) =>
        _productosSucursalesRepositorio
        .GetQueryable(Id)
        .Where(x => x.Estado)
        .ProjectTo<ProductoSucursalesViewModel>(_mapper.ConfigurationProvider); 


    public async Task<ValidationResult> InactivateAsync(Guid id)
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
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productosSucursalesRepositorio.InactivateAsync(entidad);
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
                validar.Errors.Add(new ValidationFailure("Producto", "El id no puede ser nulo."));
                return;
            }
            var entidad = await _productosSucursalesRepositorio.GetByIdAsync(id);
            if (entidad == null)
            {
                validar.Errors.Add(new ValidationFailure("Producto", "La compañía no existe."));
                return;
            }
            var resultado = await _productosSucursalesRepositorio.DeleteAsync(entidad);
            foreach (var error in resultado.Errors)
                validar.Errors.Add(error);
        });
    }

}
