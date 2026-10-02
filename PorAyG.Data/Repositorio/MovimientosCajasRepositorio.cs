using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PorAyG.Data.Data;
using PorAyG.Data.Helpers;
using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Helpers;
using PosAyG.Dominio.Interfaz;

namespace PorAyG.Data.Repositorio;

public class MovimientosCajasRepositorio : BaseValidationRepositorio, IMovimientosCajasRepositorio
{
    private readonly ApplicationDbContext _context;
    private readonly ISessionServicios _sessionServicios;

    public MovimientosCajasRepositorio(ApplicationDbContext context, ISessionServicios sessionServicios)
    {
        _context = context;
        _sessionServicios = sessionServicios;
    }

    public IQueryable<MovimientosCajas> GetQueryable() =>
        _context.Cajas
                .Include(x => x.MovimientosCaja)
                    .ThenInclude(x => x.Caja.Sucursal)
                .Include(x => x.MovimientosCaja)
                    .ThenInclude(x => x.Caja.Usuario)
                .AsSplitQuery()
                .FiltrarPorSucursalesAsignadas(_sessionServicios, null, x => x.SucursalId)
                .AsQueryable()
                .SelectMany(m => m.MovimientosCaja);

    public async Task<ValidationResult> AddAsync(MovimientosCajas entidad)
    {
        return await EjecutarAsync(async (validar) =>
        {
            if (validar.IsValid)
            {
                await _context.MovimientosCajas.AddAsync(entidad);
                await _context.SaveChangesAsync();
            }
        });
    }



}
