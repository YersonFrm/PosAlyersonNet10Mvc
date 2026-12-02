namespace PosAlyersonNet10Mvc.Helpers;

public sealed record PermisoEspecialInfo(string Value, string Label, string Icono, string Color);

public static class PermisosEspeciales
{
    public const string GestionarSucursales = "gestionar_sucursales_asignadas";
    public const string VerAuditoria = "Auditoria_ver";
    public const string CerrarCajaAjena = "cerrar_caja_ajena";

    public static readonly IReadOnlyList<PermisoEspecialInfo> Todos = new[]
    {
        new PermisoEspecialInfo("anular_ventas",                "Anular ventas",                    "ti-ban",          "danger"),
        new PermisoEspecialInfo("reabrir_entrada",              "Reabrir entrada de mercancía",     "ti-lock-open",     "warning"),
        new PermisoEspecialInfo(CerrarCajaAjena,                "Cerrar caja de otro usuario",      "ti-building-bank", "warning"),
        new PermisoEspecialInfo("ver_reportes_sucursales",      "Ver reportes de las sucursales",   "ti-chart-bar",     "info"),
        new PermisoEspecialInfo("exportar_reportes",            "Exportar reportes",                "ti-file-export",   "info"),
        new PermisoEspecialInfo("gestionar_descuentos",         "Gestionar descuentos",             "ti-discount",      "success"),
        new PermisoEspecialInfo("ver_costos_productos",         "Ver costos de productos",          "ti-eye-dollar",    "success"),
        new PermisoEspecialInfo(GestionarSucursales,            "Gestionar sucursales asignadas",   "ti-building",      "primary"),
        new PermisoEspecialInfo(VerAuditoria,                   "Ver auditoría del sistema",        "ti-history",       "primary"),
        new PermisoEspecialInfo("confirmar_entradamercancias",  "Confirmar entrada de mercancía",   "ti-check",         "success"),
        new PermisoEspecialInfo("anular_entradamercancias",     "Anular entrada de mercancía",      "ti-trash",         "danger"),
    };

    public static bool EsValido(string valor)
        => Todos.Any(p => string.Equals(p.Value, valor, StringComparison.OrdinalIgnoreCase));
}