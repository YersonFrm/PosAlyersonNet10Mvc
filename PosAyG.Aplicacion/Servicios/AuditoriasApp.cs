using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Servicios;

public class AuditoriasApp : BaseValidationAplicacion, IAuditoriasApp
{
    private readonly IAuditoriaRepositorio _auditoriaRepositorio;
    private readonly IMapper _mapper;

    public AuditoriasApp(IAuditoriaRepositorio auditoriaRepositorio, IMapper mapper)
    {
        _auditoriaRepositorio = auditoriaRepositorio;
        _mapper = mapper;
    }

    public async Task<DtResult<AuditoriaDetalleViewModel>> GetAllQueryAsync(DtParameters dtParameters,
                                                                            string? fechaDesde = null,
                                                                            string? fechaHasta = null,
                                                                            string? accion = null,
                                                                            string? entidad = null)
    {
        var query = await _auditoriaRepositorio.GetQueryable();

        if (!string.IsNullOrEmpty(fechaDesde) && DateTime.TryParse(fechaDesde, out var desde))
            query = query.Where(x => x.Fecha >= desde);

        if (!string.IsNullOrEmpty(fechaHasta) && DateTime.TryParse(fechaHasta, out var hasta))
            query = query.Where(x => x.Fecha <= hasta.AddDays(1).AddSeconds(-1));

        if (!string.IsNullOrEmpty(accion))
            query = query.Where(x => x.Accion == accion);

        if (!string.IsNullOrEmpty(entidad))
            query = query.Where(x => x.Entidad == entidad);

        var queryFilter = query.ProjectTo<AuditoriaDetalleViewModel>(_mapper.ConfigurationProvider);
        return queryFilter.AplicarFiltroGenerico(dtParameters);
    }

    public async Task<AuditoriaDetalleViewModel?> GetByIdAsync(Guid id)
    {
        var entidad = await _auditoriaRepositorio.GetByIdAsync(id);
        return _mapper.Map<AuditoriaDetalleViewModel>(entidad);
    }

    public async Task<List<string>> GetEntidadesDistintiasAsync()
    {
        var query = await _auditoriaRepositorio.GetQueryable();
        return await query.Select(x => x.Entidad)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

}
