using ClosedXML.Excel;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels.Admin;
using PosAyG.Share.ViewsModels.Inventario;

namespace PosAyG.Share.Reportes.Productos;

public static class ExportarProductoExcel
{
    public static  (MemoryStream, string)  ProductosExcel(ISessionServicios session,
                                                          IEnumerable<ProductoSucursalesViewModel> productos,
                                                          IEnumerable<SucursalesViewModel> sucursales,
                                                          Guid? sucursalId = null)
    {
        bool esReporteMultiple = false;

        var tienePermisoTodas = session.IsSuperAdmin
             || session.ObtenerSucursalesDisponibles().Count > 1;

        if (tienePermisoTodas)
        {
            if (!sucursalId.HasValue)
            {
                esReporteMultiple = true;
            }
        }
        using var workbook = new XLWorkbook();

        if (esReporteMultiple)
        {
            // ← Dos hojas (Normal / Bajo) por cada sucursal
            var gruposPorSucursal = productos
                .GroupBy(x => x.NombreSucursal)
                .OrderBy(g => g.Key);

            foreach (var grupo in gruposPorSucursal)
            {
                var nombreSucursal = LimpiarNombreHoja(grupo.Key ?? "Sin sucursal");

                var normales = grupo
                    .Where(x => x.StockActual > x.StockMinimo)
                    .OrderBy(x => x.NombreProducto)
                    .ToList();

                var bajos = grupo
                    .Where(x => x.StockActual <= x.StockMinimo)
                    .OrderBy(x => x.NombreProducto)
                    .ToList();

                var wsNormal = workbook.Worksheets.Add($"{nombreSucursal} - Normal");
                AgregarEncabezadosInventario(wsNormal);
                AgregarFilasInventario(wsNormal, normales, 2);
                wsNormal.Columns().AdjustToContents();

                var wsBajo = workbook.Worksheets.Add($"{nombreSucursal} - Bajo");
                AgregarEncabezadosInventario(wsBajo);
                AgregarFilasInventario(wsBajo, bajos, 2, esBajo: true);
                wsBajo.Columns().AdjustToContents();
            }
        }
        else
        {
            // ── Hoja 1: Stock normal ──────────────────────────────────────────────
            var wsNormal = workbook.Worksheets.Add("Stock Normal");

            var normales = productos
                .Where(x => x.StockActual > x.StockMinimo)
                .OrderBy(x => x.NombreProducto)
                .ToList();
            AgregarEncabezadosInventario(wsNormal);
            AgregarFilasInventario(wsNormal, normales, 2);
            wsNormal.Columns().AdjustToContents();

            // ── Hoja 2: Stock bajo ────────────────────────────────────────────────
            var wsBajo = workbook.Worksheets.Add("Stock Bajo");
            var bajos = productos
                .Where(x => x.StockActual <= x.StockMinimo)
                .OrderBy(x => x.NombreProducto)
                .ToList();
            AgregarEncabezadosInventario(wsBajo);
            AgregarFilasInventario(wsBajo, bajos, 2, esBajo: true);
            wsBajo.Columns().AdjustToContents();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        var nombreArchivo = esReporteMultiple
            ? $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-Todas-Sucursales.xlsx"
            : $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-{sucursales?.FirstOrDefault()!.Nombre}.xlsx";

        return (stream, nombreArchivo);
    }
    private static string LimpiarNombreHoja(string nombre)
    {
        var invalidos = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        foreach (var c in invalidos)
            nombre = nombre.Replace(c, '-');

        return nombre.Length > 25 ? nombre[..25] : nombre;
    }
    private static void AgregarEncabezadosInventario(IXLWorksheet ws)
    {
        var headers = new[] { "Nombre", "Categoría", "Proveedor",
                              "Stock Actual", "Stock Mínimo",
                              "Precio Compra", "Precio Venta", "Estado" };

        for (int i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];

        var headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
    }
    private static void AgregarFilasInventario(IXLWorksheet ws,
                                        List<ProductoSucursalesViewModel> productos,
                                        int startRow,
                                        bool esBajo = false)
    {
        int row = startRow;
        bool alt = false;

        foreach (var p in productos)
        {
            var bg = alt ? XLColor.FromHtml("#F2F2F2") : XLColor.White;

            ws.Cell(row, 1).Value = p.NombreProducto;
            ws.Cell(row, 2).Value = p.NombreCategoria;
            ws.Cell(row, 3).Value = p.NombreProveedor;
            ws.Cell(row, 4).Value = p.StockActual;
            ws.Cell(row, 5).Value = p.StockMinimo;
            ws.Cell(row, 6).Value = p.PrecioCompra;
            ws.Cell(row, 7).Value = p.PrecioVenta;
            ws.Cell(row, 8).Value = p.StockActual == 0 ? "Sin stock" :
                                    esBajo ? "Stock bajo" : "Normal";

            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";

            // Color stock actual
            ws.Cell(row, 4).Style.Font.FontColor = p.StockActual == 0
                ? XLColor.FromHtml("#DC3545")
                : esBajo ? XLColor.FromHtml("#FFC107")
                : XLColor.FromHtml("#198754");

            //// Color estado
            ws.Cell(row, 8).Style.Font.FontColor = p.StockActual == 0
                ? XLColor.FromHtml("#DC3545")
                : esBajo ? XLColor.FromHtml("#FFC107")
                : XLColor.FromHtml("#198754");

            ws.Range(row, 1, row, 8).Style.Fill.BackgroundColor = bg;
            alt = !alt;
            row++;
        }

        // Fila total
        row++;
        ws.Cell(row, 3).Value = "Total productos:";
        ws.Cell(row, 3).Style.Font.Bold = true;
        ws.Cell(row, 4).Value = productos.Count;
        ws.Cell(row, 4).Style.Font.Bold = true;
    }
}
