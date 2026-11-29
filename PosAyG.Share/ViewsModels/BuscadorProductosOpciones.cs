namespace PosAyG.Share.ViewsModels;

public class BuscadorProductosOpciones
{
    public bool Compra { get; set; }
    public bool SoloConStock { get; set; }
    public bool AutoAgregarPorCodigo { get; set; }
    public bool RequiereSucursal { get; set; }
    public string? SucursalExpr { get; set; }              // expresión del padre, p. ej. "sucursalId"
    public string OnSeleccionar { get; set; } = "null";    // p. ej. "(p) => agregarProducto(p)"
    public string Placeholder { get; set; } = "Buscar producto por nombre...";
    public string OnNoEncontrado { get; set; } = "null";
}