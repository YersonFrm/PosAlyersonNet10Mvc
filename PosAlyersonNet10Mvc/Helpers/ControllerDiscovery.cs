using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using PosAlyersonNet10Mvc.Controllers;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Request.Roles;
using PosAyG.Share.ViewsModels.Admin;
using System.Reflection;

namespace PosAlyersonNet10Mvc.Helpers;

public class ControllerDiscovery
{
    private readonly ApplicationPartManager _partManager;
    private readonly ISessionServicios _session;
    public ControllerDiscovery(ApplicationPartManager partManager, ISessionServicios session)
    {
        _partManager = partManager;
        _session = session;
    }

    /// <summary>
    /// Metodo que devuelve los contraladores que existen en esta aplicacion
    /// </summary>
    /// <returns>IEnumerable<ControllerAccionesViewModel></returns>
    public IEnumerable<ControllerAccionesRequest> ObtenerControladores()
    {
        var feature = new ControllerFeature();
        _partManager.PopulateFeature(feature);

        bool isVendedor = _session.IsVendedor;

        if (isVendedor)
        {
            string[] botonesVendedor =
            {
                "btnCerrarCaja",
                "btnRegistroMovimientos",
                //"btnCerrarSession",
                "btnVerCotizaciones"
            };

            return botonesVendedor.Select(b =>
            {
                var displayTitulo = b switch
                {
                    "btnCerrarCaja" => "Cerrar Caja",
                    "btnRegistroMovimientos" => "Movimientos",
                    //"btnCerrarSession" => "Cerrar session",
                    "btnVerCotizaciones" => "Pre-ventas",
                    _ => b
                };

                return new ControllerAccionesRequest
                {
                    Tipo = null,
                    NombreModulo = displayTitulo,
                    NombreController = b,
                    AreaController = "Ventas",
                    OrdenModulo = 0
                };
            });
        }

        var puedeVerAuditoria = _session.IsSuperAdmin
            || _session.TienePermisoEspecial(PermisosEspeciales.VerAuditoria);

        return feature.Controllers
            .Where(c => !c.IsAbstract)
            .Where(c => !c.IsDefined(typeof(NonControllerAttribute)))
            .Select(c =>
            {
                var displayNameController = c.Name;

                var displayNameModulo = c.GetCustomAttribute<ControllerDisplayNameAttribute>()?.Name
                    ?? c.Name.Replace("Controller", string.Empty);

                var displayArea = c.GetCustomAttribute<ControllerDisplayNameAttribute>()?.Area
                    ?? string.Empty;

                var displayOrden = c.GetCustomAttribute<ControllerDisplayNameAttribute>()?.Orden
                    ?? 0;
                var area = c.GetCustomAttribute<AreaAttribute>()?.RouteValue;

                var isVisiable = c.GetCustomAttribute<ControllerDisplayNameAttribute>()?.VisibleOn
                    ?? false;

                return new ControllerAccionesRequest
                {
                    Tipo = c.AsType(),
                    NombreModulo = displayNameModulo,
                    NombreController = displayNameController,
                    AreaController = area,
                    AreaModulo = displayArea,
                    OrdenModulo = displayOrden,
                    EsVisible = isVisiable
                };
            })
            .Where(x => x.EsVisible)
            .Where(x => x.NombreController != nameof(AuditoriaController) || puedeVerAuditoria)
            .OrderBy(x => x.OrdenModulo)
            .OrderByDescending(z => z.AreaModulo == string.Empty);        

    }
}

