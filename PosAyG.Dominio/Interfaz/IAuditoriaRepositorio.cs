using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IAuditoriaRepositorio
{
    Task<Auditoria?> GetByIdAsync(Guid id);
    Task<IQueryable<Auditoria>> GetQueryable();
}
