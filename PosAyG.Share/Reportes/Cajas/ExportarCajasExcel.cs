using ClosedXML.Excel;
using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.ViewsModels.Admin;

namespace PosAyG.Share.Reportes.Cajas;

public static class ExportarCajasExcel
{

    public static (MemoryStream, string) MovimientoCajaExcel(IEnumerable<SucursalesViewModel> sucursales,
                                                             IEnumerable<MovimientosCajaViewModel> movimientos,
                                                             bool esReporteMultiple,
                                                             string fechaDesde,
                                                             string fechaHasta)
    {
        using var workbook = new XLWorkbook();

        if (esReporteMultiple)
        {
            // ← Una hoja por sucursal
            var gruposPorSucursal = movimientos
                .GroupBy(x => x.NombreSucursal)
                .OrderBy(g => g.Key);

            foreach (var grupo in gruposPorSucursal)
            {
                var nombreHoja = LimpiarNombreHoja(grupo.Key ?? "Sin sucursal");
                var ws = workbook.Worksheets.Add(nombreHoja);
                LlenarHojaMovimientos(ws, grupo.ToList());
            }
        }
        else
        {
            var ws = workbook.Worksheets.Add("Movimientos de Caja");
            LlenarHojaMovimientos(ws, movimientos.ToList());
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        var nombreArchivo = esReporteMultiple
            ? "Reportes-Movimientos-Todas-Sucursales"
            : $"Reporte-Movimiento-{sucursales.FirstOrDefault()!.Nombre}";

        if (!string.IsNullOrEmpty(fechaDesde) && !string.IsNullOrEmpty(fechaHasta))
            nombreArchivo += $"_{fechaDesde}_al_{fechaHasta}";

        return (stream, nombreArchivo);
    }

    // ← Genera encabezados + filas + totales para una hoja de movimientos
    private static void LlenarHojaMovimientos(IXLWorksheet ws, List<MovimientosCajaViewModel> movimientos)
    {
        var headers = new[] { "Fecha", "Caja", "Usuario", "Tipo", "Monto", "Motivo" };

        for (int i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];

        var headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        int row = 2;
        bool alt = false;
        foreach (var m in movimientos)
        {
            var bg = alt ? XLColor.FromHtml("#F2F2F2") : XLColor.White;

            ws.Cell(row, 1).Value = m.Fecha.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 2).Value = m.NombreCaja;
            ws.Cell(row, 3).Value = m.NombreUsuario;
            ws.Cell(row, 4).Value = m.Tipo;
            ws.Cell(row, 5).Value = m.Monto;
            ws.Cell(row, 6).Value = m.Concepto;

            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 4).Style.Font.FontColor = m.Tipo == "Entrada"
                ? XLColor.FromHtml("#198754")
                : XLColor.FromHtml("#DC3545");

            ws.Range(row, 1, row, headers.Length).Style.Fill.BackgroundColor = bg;

            alt = !alt;
            row++;
        }

        // ── Totales ───────────────────────────────────────────────────────────────
        row++;
        var entradas = movimientos.Where(x => x.Tipo == "Entrada").Sum(x => x.Monto);
        var salidas = movimientos.Where(x => x.Tipo == "Salida").Sum(x => x.Monto);

        ws.Cell(row, 4).Value = "Total Entradas:";
        ws.Cell(row, 4).Style.Font.Bold = true;
        ws.Cell(row, 5).Value = entradas;
        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        ws.Cell(row, 5).Style.Font.FontColor = XLColor.FromHtml("#198754");

        row++;
        ws.Cell(row, 4).Value = "Total Salidas:";
        ws.Cell(row, 4).Style.Font.Bold = true;
        ws.Cell(row, 5).Value = salidas;
        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        ws.Cell(row, 5).Style.Font.FontColor = XLColor.FromHtml("#DC3545");

        row++;
        ws.Cell(row, 4).Value = "Balance:";
        ws.Cell(row, 4).Style.Font.Bold = true;
        ws.Cell(row, 5).Value = entradas - salidas;
        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        ws.Cell(row, 5).Style.Font.Bold = true;
        ws.Cell(row, 5).Style.Font.FontColor = XLColor.FromHtml("#1F4E79");

        ws.Columns().AdjustToContents();
    }

    // ← Excel no permite ciertos caracteres ni nombres de hoja > 31 caracteres
    private static string LimpiarNombreHoja(string nombre)
    {
        var invalidos = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        foreach (var c in invalidos)
            nombre = nombre.Replace(c, '-');

        return nombre.Length > 31 ? nombre[..31] : nombre;
    }

}
