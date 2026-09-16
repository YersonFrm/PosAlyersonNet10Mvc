using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Querys;
using PosAyG.Share.ViewsModels;

namespace PosAyG.Aplicacion.Interfaz;

public interface IClienteApp
{
    Task<ValidationResult> AddAsync(ClientesViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<ClientesViewModel>> GetAllAsync();
    Task<DtResult<ClientesQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<ClientesViewModel?> GetByIdAsync(Guid id);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<ValidationResult> UpdateAsync(ClientesViewModel viewModel);
}
