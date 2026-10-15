using FluentValidation.Results;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Querys;
using PosAyG.Dominio.Querys.Admin;
using PosAyG.Dominio.Request.Sucursal;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Interfaz;

public interface ISucursalesApp
{
    Task<ValidationResult<SucursalActivaResultado>> ActivarSucursalAsync(Guid sucursalId);
    Task<ValidationResult> AddAsync(SucursalesViewModel viewModel);
    Task<ValidationResult> DeleteAsync(Guid id);
    Task<IEnumerable<SucursalesViewModel>> GetAllAsync(bool sinFiltro = false);
    Task<DtResult<SucursalesQuerys>> GetAllQueryAsync(DtParameters dtParameters);
    Task<SucursalesViewModel?> GetByIdAsync(Guid? id = null);
    Task<ValidationResult> InactivateAsync(Guid id);
    Task<List<Sucursales>> ObtenerElegiblesAsync();
    Task<ValidationResult> UpdateAsync(SucursalesViewModel viewModel);
}
