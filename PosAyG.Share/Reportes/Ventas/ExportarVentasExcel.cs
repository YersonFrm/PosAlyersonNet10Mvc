using ClosedXML.Excel;
using PosAyG.Dominio.Querys.Ventas;

namespace PosAyG.Share.Reportes.Ventas;

public static class ExportarVentasExcel
{
    public static MemoryStream ExportarListadoExcel(List<VentasQuerys> ventas,bool esReporteMultiple = false)
    {
        using var workbook = new XLWorkbook();

        if (esReporteMultiple)
        {
            var gruposPorSucursal = ventas
                .GroupBy(x => x.NombreSucursal)
                .OrderBy(g => g.Key);

            foreach (var grupo in gruposPorSucursal)
            {
                var nombreHoja = LimpiarNombreHoja(grupo.Key ?? "Sin sucursal");
                var ws = workbook.Worksheets.Add(nombreHoja);
                LlenarHojaVentas(ws, grupo.ToList());
            }
        }
        else
        {
            var ws = workbook.Worksheets.Add("Ventas");
            LlenarHojaVentas(ws, ventas.ToList());
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        return stream;
    }

    public static MemoryStream ExportarExcel(VentasQuerys venta)
    {
        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var ws = workbook.Worksheets.Add("Detalle Venta");

        // ── Encabezado ────────────────────────────────────────────────────────
        ws.Cell(1, 1).Value = "Folio";
        ws.Cell(1, 2).Value = venta.Folio;
        ws.Cell(2, 1).Value = "Fecha";
        ws.Cell(2, 2).Value = venta.Fecha.ToString("dd/MM/yyyy HH:mm");
        ws.Cell(3, 1).Value = "Cliente";
        ws.Cell(3, 2).Value = venta.NombreCliente ?? "Consumidor Final";
        ws.Cell(4, 1).Value = "NCF";
        ws.Cell(4, 2).Value = venta.NCF ?? "N/A";
        ws.Cell(5, 1).Value = "Cajero";
        ws.Cell(5, 2).Value = venta.NombreUsuario;
        ws.Cell(6, 1).Value = "Caja";
        ws.Cell(6, 2).Value = venta.NombreCaja;
        ws.Cell(7, 1).Value = "Método de Pago";
        ws.Cell(7, 2).Value = venta.MetodoPago;
        ws.Cell(8, 1).Value = "Estado";
        ws.Cell(8, 2).Value = venta.Estado;

        // Estilo encabezado
        var headerRange = ws.Range("A1:A8");
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#1F4E79");
        headerRange.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;

        // ── Tabla detalle ─────────────────────────────────────────────────────
        int row = 10;
        ws.Cell(row, 1).Value = "Producto";
        ws.Cell(row, 2).Value = "Cantidad";
        ws.Cell(row, 3).Value = "Precio Unit.";
        ws.Cell(row, 4).Value = "Descuento";
        ws.Cell(row, 5).Value = "Subtotal";

        var thRange = ws.Range(row, 1, row, 5);
        thRange.Style.Font.Bold = true;
        thRange.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromHtml("#2E75B6");
        thRange.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
        thRange.Style.Alignment.Horizontal = ClosedXML.Excel.XLAlignmentHorizontalValues.Center;

        row++;
        bool alt = false;
        foreach (var d in venta.DetalleVentas)
        {
            var bg = alt
                ? ClosedXML.Excel.XLColor.FromHtml("#F2F2F2")
                : ClosedXML.Excel.XLColor.White;

            ws.Cell(row, 1).Value = d.Nombre;
            ws.Cell(row, 2).Value = d.Cantidad;
            ws.Cell(row, 3).Value = d.PrecioUnitario;
            ws.Cell(row, 4).Value = d.DescuentoLinea;
            ws.Cell(row, 5).Value = d.Subtotal;

            ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = bg;
            ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";

            alt = !alt;
            row++;
        }

        // ── Totales ───────────────────────────────────────────────────────────
        row++;
        ws.Cell(row, 4).Value = "Subtotal:";
        ws.Cell(row, 5).Value = venta.SubTotal;
        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        row++;

        if (venta.Descuento > 0)
        {
            ws.Cell(row, 4).Value = "Descuento:";
            ws.Cell(row, 5).Value = venta.Descuento;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
            row++;
        }

        ws.Cell(row, 4).Value = "TOTAL:";
        ws.Cell(row, 5).Value = venta.Total;
        ws.Cell(row, 4).Style.Font.Bold = true;
        ws.Cell(row, 5).Style.Font.Bold = true;
        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
        ws.Cell(row, 5).Style.Font.FontColor = ClosedXML.Excel.XLColor.FromHtml("#1F4E79");

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Seek(0, SeekOrigin.Begin);

        return stream;
    }



    private static void LlenarHojaVentas(IXLWorksheet ws, List<VentasQuerys> ventas)
    {
        var headers = new[] { "Folio", "Fecha", "Cliente", "Cantidad", "NCF", "Método de Pago",
                          "Subtotal", "Descuento", "Total", "Estado", "Cajero" };

        for (int i = 0; i < headers.Length; i++)
            ws.Cell(1, i + 1).Value = headers[i];

        var headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");
        headerRange.Style.Font.FontColor = XLColor.White;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        int row = 2;
        bool alt = false;
        foreach (var v in ventas)
        {
            var bg = alt ? XLColor.FromHtml("#F2F2F2") : XLColor.White;

            ws.Cell(row, 1).Value = v.Folio;
            ws.Cell(row, 2).Value = v.Fecha.ToString("dd/MM/yyyy HH:mm");
            ws.Cell(row, 3).Value = v.NombreCliente ?? "Consumidor Final";
            ws.Cell(row, 4).Value = v.Cantidad;
            ws.Cell(row, 5).Value = v.NCF ?? "N/A";
            ws.Cell(row, 6).Value = v.MetodoPago;
            ws.Cell(row, 7).Value = v.SubTotal;
            ws.Cell(row, 8).Value = v.Descuento;
            ws.Cell(row, 9).Value = v.Total;
            ws.Cell(row, 10).Value = v.Estado;
            ws.Cell(row, 11).Value = v.NombreUsuario;

            ws.Range(row, 1, row, headers.Length).Style.Fill.BackgroundColor = bg;
            ws.Cell(row, 7).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 8).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 9).Style.NumberFormat.Format = "#,##0.00";

            alt = !alt;
            row++;
        }

        // ── Fila de totales ───────────────────────────────────────────────────────
        row++;
        ws.Cell(row, 8).Value = "TOTAL:";
        ws.Cell(row, 8).Style.Font.Bold = true;
        ws.Cell(row, 9).Value = ventas.Sum(x => x.Total);
        ws.Cell(row, 9).Style.Font.Bold = true;
        ws.Cell(row, 9).Style.NumberFormat.Format = "#,##0.00";
        ws.Cell(row, 9).Style.Font.FontColor = XLColor.FromHtml("#1F4E79");

        ws.Columns().AdjustToContents();
    }

    private static string LimpiarNombreHoja(string nombre)
    {
        var invalidos = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        foreach (var c in invalidos)
            nombre = nombre.Replace(c, '-');

        return nombre.Length > 31 ? nombre[..31] : nombre;
    }


}
