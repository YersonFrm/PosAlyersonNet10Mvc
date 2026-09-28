using FluentValidation.Results;
using PosAyG.Dominio.Entidades;

namespace PosAyG.Dominio.Interfaz;

public interface IMovimientosCajasRepositorio
{
    Task<ValidationResult> AddAsync(MovimientosCajas entidad);
    IQueryable<MovimientosCajas> GetQueryable();
}
