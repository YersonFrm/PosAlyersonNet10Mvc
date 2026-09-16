using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Interfaz;

public interface IAuditoriasApp
{
    Task<DtResult<AuditoriaDetalleViewModel>> GetAllQueryAsync(DtParameters dtParameters);
    Task<AuditoriaDetalleViewModel?> GetByIdAsync(Guid id);
    Task<List<string>> GetEntidadesDistintiasAsync();
}
