using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using PosAyG.Aplicacion.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Querys;
using PosAyG.Share.ViewsModels;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Aplicacion.Servicios;

public class AuditoriasApp : BaseAplicacion, IAuditoriasApp
{
    private readonly IAuditoriaRepositorio _auditoriaRepositorio;
    private readonly IMapper _mapper;

    public AuditoriasApp(IAuditoriaRepositorio auditoriaRepositorio, IMapper mapper)
    {
        _auditoriaRepositorio = auditoriaRepositorio;
        _mapper = mapper;
    }

    public async Task<DtResult<AuditoriaDetalleViewModel>> GetAllQueryAsync(DtParameters dtParameters)
    {
        var query = await _auditoriaRepositorio.GetQueryable();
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
