using FluentValidation.Results;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class ProductosImagenesRepositorio : BaseValidationRepositorio, IProductoImagenesRepositorio
{
    private readonly ApplicationDbContext _context;
    public ProductosImagenesRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<ProductoImagenes> GetAllAsync() =>
            _context.ProductoImagenes
                    .OrderBy(x => x.Orden)
                    .AsQueryable();

    public async Task<ProductoImagenes?> GetByIdAsync(Guid Id) =>
        await _context.ProductoImagenes
                      .FindAsync(Id);

    public async Task<ValidationResult> AddAsync(ProductoImagenes entidad) =>
        await EjecutarAsync(async (validar) =>
        {
            await _context.ProductoImagenes.AddAsync(entidad);
            await _context.SaveChangesAsync();
        });

    public async Task<ValidationResult> UpdateAsync(ProductoImagenes entidad) =>
       await EjecutarAsync(async (validar) =>
       {
           _context.ProductoImagenes.Update(entidad);
           await _context.SaveChangesAsync();
       });
    public async Task<ValidationResult> UpdateAsync(List<ProductoImagenes> entidad) =>
       await EjecutarAsync(async (validar) =>
       {
           _context.ProductoImagenes.UpdateRange(entidad);
           await _context.SaveChangesAsync();
       });

    public async Task<ValidationResult> DeleteAsync(ProductoImagenes entidad) =>
        await EjecutarAsync(async (validar) =>
        {
            _context.ProductoImagenes.Remove(entidad);
            await _context.SaveChangesAsync();
        });

}
