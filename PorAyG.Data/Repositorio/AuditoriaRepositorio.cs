using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class AuditoriaRepositorio : BaseValidationRepositorio, IAuditoriaRepositorio
{
    private readonly ApplicationDbContext _context;

    public AuditoriaRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IQueryable<Auditoria>> GetQueryable()
        => _context.Auditorias
            .Include(x => x.Usuario)
            .AsQueryable();

    public async Task<Auditoria?> GetByIdAsync(Guid id)
        => await _context.Auditorias.FindAsync(id);

}
