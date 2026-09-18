using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Interfaz;

public interface IAuditoriasApp
{
    Task<DtResult<AuditoriaDetalleViewModel>> GetAllQueryAsync(DtParameters dtParameters, 
                                                               string? fechaDesde = null,
                                                               string? fechaHasta = null,
                                                               string? accion = null,
                                                               string? entidad = null);
    Task<AuditoriaDetalleViewModel?> GetByIdAsync(Guid id);
    Task<List<string>> GetEntidadesDistintiasAsync();
}
