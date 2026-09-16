using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IClienteRepositorio
{
    Task<ValidationResult> AddAsync(Clientes compania);
    Task<ValidationResult> DeleteAsync(Clientes compania);
    Task<IQueryable<Clientes>> GetQueryable();
    Task<Clientes?> GetByIdAsync(Guid id);
    Task<ValidationResult> InactivateAsync(Clientes compania);
    Task<ValidationResult> UpdateAsync(Clientes compania);
}
