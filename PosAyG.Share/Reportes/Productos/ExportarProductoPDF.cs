using PosAyG.Share.ViewsModels.Admin;
using PosAyG.Share.ViewsModels.Inventario;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.Productos;

public class ExportarProductoPDF : IDocument
{
    private readonly IEnumerable<ProductoSucursalesViewModel> _productos;
    private readonly IEnumerable<SucursalesViewModel>? _sucursales;
    private readonly bool _esMultiple;

    public ExportarProductoPDF(IEnumerable<ProductoSucursalesViewModel> productos,
                               IEnumerable<SucursalesViewModel>? sucursales,
                               bool esMultiple)
    {
        _productos = productos;
        _sucursales = sucursales;
        _esMultiple = esMultiple;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    // ← Sucursal única cuando NO es múltiple
    private SucursalesViewModel? SucursalUnica => _sucursales?.FirstOrDefault();

    private SucursalesViewModel? ObtenerSucursalPorNombre(string? nombre)
        => _sucursales?.FirstOrDefault(x => x.Nombre == nombre);

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.Margin(2, Unit.Centimetre);
            page.DefaultTextStyle(x => x.FontSize(10));
            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    void ComposeHeader(IContainer container)
    {
        // ← Modo individual: header con logo/datos de la única sucursal
        // ← Modo múltiple: header genérico, sin logo específico
        var sucursal = _esMultiple ? null : SucursalUnica;

        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.ConstantItem(90).Column(c =>
                {
                    var base64Limpio = sucursal.LogoBase64.Contains(",")
                        ? sucursal.LogoBase64.Split(',')[1]
                        : sucursal.LogoBase64;

                    var logoBytes = Convert.FromBase64String(base64Limpio);
                    c.Item().Width(45).Image(logoBytes);
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text(sucursal?.Nombre ?? (_esMultiple ? "Reporte Consolidado" : ""))
                        .FontSize(16).Bold().FontColor(Colors.Grey.Darken3);

                    if (!_esMultiple)
                    {
                        c.Item().Text($"RNC: {sucursal?.RNC ?? ""}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        c.Item().Text(sucursal?.Direccion ?? "")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        c.Item().Text($"Tel: {sucursal?.Telefono ?? ""}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                });

                row.ConstantItem(170).Column(c =>
                {
                    c.Item().Background("#1F4E79").Padding(8).Column(inner =>
                    {
                        inner.Item().Text("REPORTE DE INVENTARIO")
                            .FontSize(11).Bold().FontColor(Colors.White).AlignCenter();

                        inner.Item().Text(_esMultiple
                                ? "Todas las sucursales"
                                : sucursal?.Nombre ?? "")
                            .FontSize(8).FontColor(Colors.White).AlignCenter();

                        inner.Item().Text(DateTime.Now.ToString("dd/MM/yyyy"))
                            .FontSize(9).FontColor(Colors.White).AlignCenter();
                    });
                });
            });

            col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#2E75B6");
        });
    }

    void ComposeContent(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C",
            new System.Globalization.CultureInfo("es-DO"));

        if (_esMultiple)
        {
            var gruposPorSucursal = _productos
                .GroupBy(x => x.NombreSucursal)
                .OrderBy(g => g.Key);

            container.Column(col =>
            {
                bool primero = true;
                foreach (var grupo in gruposPorSucursal)
                {
                    if (!primero) col.Item().PageBreak();
                    primero = false;

                    var sucursal = ObtenerSucursalPorNombre(grupo.Key);

                    // ← Mini header con los datos de ESTA sucursal específica
                    col.Item().Background("#E7F1FF").Padding(10).Row(row =>
                    {
                        row.ConstantItem(50).Column(c =>
                        {
                            if (!string.IsNullOrEmpty(sucursal?.LogoBase64))
                            {
                                var base64Limpio = sucursal.LogoBase64.Contains(",")
                                                 ? sucursal.LogoBase64.Split(',')[1]
                                                 : sucursal.LogoBase64;

                                var logoBytes = Convert.FromBase64String(base64Limpio);
                                c.Item().Width(45).Image(logoBytes);
                            }
                        });

                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text($"{sucursal?.Nombre ?? grupo.Key}")
                                .FontSize(13).Bold().FontColor("#1F4E79");
                            c.Item().Text($"RNC: {sucursal?.RNC ?? ""}")
                                .FontSize(8).FontColor(Colors.Grey.Darken1);
                            c.Item().Text(sucursal?.Direccion ?? "")
                                .FontSize(8).FontColor(Colors.Grey.Darken1);
                        });
                    });

                    col.Item().PaddingTop(8).Element(c =>
                        ComposeResumenYTablas(c, grupo.ToList(), fmt));
                }
            });
        }
        else
        {
            container.Element(c =>
                ComposeResumenYTablas(c, _productos.ToList(), fmt));
        }
    }

    void ComposeResumenYTablas(IContainer container,
        List<ProductoSucursalesViewModel> productos,
        Func<decimal, string> fmt)
    {
        var normales = productos
            .Where(x => x.StockActual > x.StockMinimo)
            .OrderBy(x => x.NombreProducto)
            .ToList();

        var bajos = productos
            .Where(x => x.StockActual <= x.StockMinimo)
            .OrderBy(x => x.NombreProducto)
            .ToList();

        container.Column(col =>
        {
            col.Item().PaddingVertical(10).Row(row =>
            {
                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("TOTAL PRODUCTOS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(productos.Count.ToString())
                            .FontSize(14).Bold().FontColor("#1F4E79");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("STOCK NORMAL").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(normales.Count.ToString())
                            .FontSize(14).Bold().FontColor("#198754");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("STOCK BAJO").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(bajos.Count.ToString())
                            .FontSize(14).Bold().FontColor("#DC3545");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("SIN STOCK").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(productos.Count(x => x.StockActual == 0).ToString())
                            .FontSize(14).Bold().FontColor("#DC3545");
                    });
            });

            col.Item().PaddingTop(10).Text("Productos con Stock Normal")
                .FontSize(12).Bold().FontColor("#198754");

            col.Item().PaddingTop(5).Element(c =>
                ComposeTablaInventario(c, normales, fmt, esBajo: false));

            col.Item().PaddingTop(15).Text("Productos con Stock Bajo o Sin Stock")
                .FontSize(12).Bold().FontColor("#DC3545");

            col.Item().PaddingTop(5).Element(c =>
                ComposeTablaInventario(c, bajos, fmt, esBajo: true));
        });
    }

    void ComposeTablaInventario(IContainer container,
        List<ProductoSucursalesViewModel> productos,
        Func<decimal, string> fmt,
        bool esBajo)
    {
        if (!productos.Any())
        {
            container.Text("Sin productos en esta categoría.")
                .FontSize(9).Italic().FontColor(Colors.Grey.Medium);
            return;
        }

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(3);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(1);
                cols.RelativeColumn(1);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
            });

            var headerColor = esBajo ? "#DC3545" : "#198754";

            table.Header(header =>
            {
                void H(string text) => header.Cell()
                    .Background(headerColor).Padding(5)
                    .Text(text).Bold().FontColor(Colors.White).FontSize(9);

                H("Nombre");
                H("Categoría");
                H("Proveedor");
                H("Stock");
                H("Mín.");
                H("P. Compra");
                H("P. Venta");
            });

            bool alt = false;
            foreach (var p in productos)
            {
                var bg = alt ? "#F2F2F2" : "#FFFFFF";
                alt = !alt;

                var colorStock = p.StockActual == 0
                    ? "#DC3545"
                    : esBajo ? "#FFC107"
                    : "#198754";

                table.Cell().Background(bg).Padding(5)
                    .Text(p.NombreProducto).FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(p.NombreCategoria).FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(p.NombreProveedor).FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(p.StockActual.ToString()).AlignCenter()
                    .FontSize(9).Bold().FontColor(colorStock);
                table.Cell().Background(bg).Padding(5)
                    .Text(p.StockMinimo.ToString()).AlignCenter().FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(fmt(p.PrecioCompra)).AlignRight().FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(fmt(p.PrecioVenta)).AlignRight().FontSize(9);
            }

            table.Cell().ColumnSpan(2).Padding(5)
                .Text($"Total: {productos.Count} productos")
                .Bold().FontSize(9);
            table.Cell().ColumnSpan(5).Text("");
        });
    }

    void ComposeFooter(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text(x =>
            {
                x.Span("Generado el: ").FontSize(8).FontColor(Colors.Grey.Medium);
                x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            });

            row.RelativeItem().AlignRight().Text(x =>
            {
                x.Span("Página ").FontSize(8).FontColor(Colors.Grey.Medium);
                x.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                x.Span(" de ").FontSize(8).FontColor(Colors.Grey.Medium);
                x.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
            });
        });
    }

}
