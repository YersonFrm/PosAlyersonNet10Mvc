using PosAyG.Dominio.Entidades;
using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.ViewsModels.Admin;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.Ventas;

public class ExportarVentasPDF : IDocument
{
    private readonly IEnumerable<VentasQuerys> _ventas;
    private readonly IEnumerable<SucursalesViewModel>? _sucursales;
    private readonly string? _fechaDesde;
    private readonly string? _fechaHasta;
    private readonly bool _esMultiple;

    public ExportarVentasPDF(IEnumerable<VentasQuerys> ventas,
                             IEnumerable<SucursalesViewModel>? sucursales,
                             string? fechaDesde,
                             string? fechaHasta,
                             bool esMultiple = false)
    {
        _ventas = ventas;
        _sucursales = sucursales;
        _fechaDesde = fechaDesde;
        _fechaHasta = fechaHasta;
        _esMultiple = esMultiple;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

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
        var sucursal = _esMultiple ? null : SucursalUnica;

        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.ConstantItem(90).Column(c =>
                {
                    if(sucursal?.LogoBase64 != null)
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
                        inner.Item().Text("REPORTE DE VENTAS")
                            .FontSize(11).Bold().FontColor(Colors.White).AlignCenter();

                        if (!string.IsNullOrEmpty(_fechaDesde) && !string.IsNullOrEmpty(_fechaHasta))
                            inner.Item().Text($"{_fechaDesde} al {_fechaHasta}")
                                .FontSize(9).FontColor(Colors.White).AlignCenter();

                        if (_esMultiple)
                            inner.Item().Text("Todas las sucursales")
                                .FontSize(8).FontColor(Colors.White).AlignCenter();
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
            var gruposPorSucursal = _ventas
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

                    col.Item().Background("#E7F1FF").Padding(10).Row(row =>
                    {
                        row.ConstantItem(50).Column(c =>
                        {
                            if (sucursal?.LogoBase64 != null)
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
                        ComposeResumenYTabla(c, grupo.ToList(), fmt));
                }
            });
        }
        else
        {
            container.Element(c =>
                ComposeResumenYTabla(c, _ventas.ToList(), fmt));
        }
    }

    void ComposeResumenYTabla(IContainer container,
        List<VentasQuerys> ventas,
        Func<decimal, string> fmt)
    {
        var completadas = ventas.Where(x => x.Estado == "Completada");

        container.Column(col =>
        {
            col.Item().PaddingVertical(10).Row(row =>
            {
                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("TOTAL VENTAS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(fmt(completadas.Sum(x => x.Total)))
                            .FontSize(14).Bold().FontColor("#198754");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("N° VENTAS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(completadas.Count().ToString())
                            .FontSize(14).Bold().FontColor("#1F4E79");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("TOTAL DESCUENTOS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(fmt(completadas.Sum(x => x.Descuento)))
                            .FontSize(14).Bold().FontColor("#FFC107");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("ANULADAS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(ventas.Count(x => x.Estado == "Anulada").ToString())
                            .FontSize(14).Bold().FontColor("#DC3545");
                    });
            });

            col.Item().PaddingTop(10).Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                });

                table.Header(header =>
                {
                    void H(string text) => header.Cell()
                        .Background("#1F4E79").Padding(5)
                        .Text(text).Bold().FontColor(Colors.White).FontSize(9);

                    H("Folio");
                    H("Fecha");
                    H("Cliente");
                    H("NCF");
                    H("Método");
                    H("Cajero");
                    H("Total");
                    H("Estado");
                });

                bool alt = false;
                foreach (var v in ventas)
                {
                    var bg = alt ? "#F2F2F2" : "#FFFFFF";
                    alt = !alt;

                    table.Cell().Background(bg).Padding(5)
                        .Text($"#{v.Folio}").FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.Fecha.ToString("dd/MM/yyyy HH:mm")).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.NombreCliente ?? "Consumidor Final").FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.NCF ?? "N/A").FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.MetodoPago).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.NombreUsuario).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(fmt(v.Total)).AlignRight().FontSize(9)
                        .FontColor(v.Estado == "Anulada" ? "#DC3545" : "#198754");
                    table.Cell().Background(bg).Padding(5)
                        .Text(v.Estado).FontSize(9)
                        .FontColor(v.Estado == "Completada" ? "#198754" :
                                   v.Estado == "Anulada" ? "#DC3545" : "#FFC107");
                }

                table.Cell().ColumnSpan(6).Padding(5)
                    .Text("TOTAL:").Bold().AlignRight().FontSize(10);
                table.Cell().Padding(5)
                    .Text(fmt(completadas.Sum(x => x.Total)))
                    .Bold().AlignRight().FontSize(10).FontColor("#198754");
                table.Cell().Padding(5).Text("");
            });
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
