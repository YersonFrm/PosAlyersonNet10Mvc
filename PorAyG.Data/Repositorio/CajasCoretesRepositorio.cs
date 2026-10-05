using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class CajasCoretesRepositorio : BaseValidationRepositorio, ICajasCoretesRepositorio
{
    private readonly ApplicationDbContext _context;

    public CajasCoretesRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public IQueryable<CortesCajas> GetQueryable() =>
        _context.CortesCajas.AsQueryable();

    public async Task<CortesCajas?> GetByIdAsync(Guid id) =>
        await _context.CortesCajas.FindAsync(id);
}
