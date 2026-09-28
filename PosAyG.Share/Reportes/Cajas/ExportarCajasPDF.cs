using PosAyG.Share.Ventas.Movimientos;
using PosAyG.Share.ViewsModels.Admin;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.Cajas;

public class ExportarCajasPDF : IDocument
{
    private readonly IEnumerable<MovimientosCajaViewModel> _movimientos;
    private readonly IEnumerable<SucursalesViewModel>? _sucursales;
    private readonly bool _esMultiple;
    private readonly string? _fechaDesde;
    private readonly string? _fechaHasta;

    public ExportarCajasPDF(IEnumerable<MovimientosCajaViewModel> movimientos,
                            IEnumerable<SucursalesViewModel>? sucursales,                            
                            string? fechaDesde,
                            string? fechaHasta,
                            bool esMultiple)
    {
        _movimientos = movimientos;
        _sucursales = sucursales;
        _esMultiple = esMultiple;
        _fechaDesde = fechaDesde;
        _fechaHasta = fechaHasta;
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
        var empresa = _esMultiple ? null : SucursalUnica;

        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                // Logo
                row.ConstantItem(90).Column(c =>
                {
                    if (!string.IsNullOrEmpty(empresa?.LogoBase64))
                    {
                        var base64Limpio = empresa.LogoBase64.Contains(",")
                                         ? empresa.LogoBase64.Split(',')[1]
                                         : empresa.LogoBase64;

                        var logoBytes = Convert.FromBase64String(base64Limpio);
                        c.Item().Width(45).Image(logoBytes);
                    }
                });


                row.RelativeItem().Column(c =>
                {
                    c.Item().Text(empresa?.Nombre ?? (_esMultiple ? "Reporte Consolidado" : ""))
                        .FontSize(16).Bold().FontColor(Colors.Grey.Darken3);

                    if (!_esMultiple)
                    {
                        c.Item().Text($"RNC: {empresa?.RNC ?? ""}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        c.Item().Text(empresa?.Direccion ?? "")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                        c.Item().Text($"Tel: {empresa?.Telefono ?? ""}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    }
                });

                // Título
                row.ConstantItem(170).Column(c =>
                {
                    c.Item().Background("#1F4E79").Padding(8).Column(inner =>
                    {
                        inner.Item().Text("MOVIMIENTOS DE CAJA")
                            .FontSize(11).Bold().FontColor(Colors.White).AlignCenter();

                        inner.Item().Text(_esMultiple
                                ? "Todas las sucursales"
                                : empresa?.Nombre ?? "")
                            .FontSize(8).FontColor(Colors.White).AlignCenter();

                        if (!string.IsNullOrEmpty(_fechaDesde) && !string.IsNullOrEmpty(_fechaHasta))
                        {
                            inner.Item().Text($"{_fechaDesde} al {_fechaHasta}")
                                .FontSize(9).FontColor(Colors.White).AlignCenter();
                        }
                    });
                });
            });

            col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#2E75B6");
        });
    }

    void ComposeContent(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C", new System.Globalization.CultureInfo("es-DO"));

        if (_esMultiple)
        {
            var gruposPorSucursal = _movimientos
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
                        ComposeResumenYTabla(c, grupo.ToList(), fmt));
                }
            });
        }
        else
        {
            container.Element(c =>
                ComposeResumenYTabla(c, _movimientos.ToList(), fmt));
        }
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

    // ← Extraje el resumen + tabla a un método reutilizable, igual que en Ventas/Inventario
    void ComposeResumenYTabla(IContainer container,
        List<MovimientosCajaViewModel> movimientos,
        Func<decimal, string> fmt)
    {
        var entradas = movimientos.Where(x => x.Tipo == "Entrada").Sum(x => x.Monto);
        var salidas = movimientos.Where(x => x.Tipo == "Salida").Sum(x => x.Monto);

        container.Column(col =>
        {
            // ── Resumen ───────────────────────────────────────────────────────────
            col.Item().PaddingVertical(10).Row(row =>
            {
                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("TOTAL ENTRADAS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(fmt(entradas)).FontSize(14)
                            .Bold().FontColor("#198754");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("TOTAL SALIDAS").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(fmt(salidas)).FontSize(14)
                            .Bold().FontColor("#DC3545");
                    });

                row.ConstantItem(10);

                row.RelativeItem().Border(1).BorderColor("#CCCCCC")
                    .Background("#F2F2F2").Padding(8).Column(c =>
                    {
                        c.Item().Text("BALANCE").FontSize(8)
                            .FontColor(Colors.Grey.Medium).Bold();
                        c.Item().Text(fmt(entradas - salidas)).FontSize(14)
                            .Bold().FontColor("#1F4E79");
                    });
            });

            // ── Tabla ─────────────────────────────────────────────────────────────
            col.Item().PaddingTop(10).Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2); // Fecha
                    cols.RelativeColumn(2); // Caja
                    cols.RelativeColumn(2); // Usuario
                    cols.RelativeColumn(1); // Tipo
                    cols.RelativeColumn(2); // Monto
                    cols.RelativeColumn(3); // Motivo
                });

                table.Header(header =>
                {
                    void H(string text) => header.Cell()
                        .Background("#1F4E79").Padding(5)
                        .Text(text).Bold().FontColor(Colors.White).FontSize(9);

                    H("Fecha");
                    H("Caja");
                    H("Usuario");
                    H("Tipo");
                    H("Monto");
                    H("Motivo");
                });

                if (!movimientos.Any())
                {
                    table.Cell().ColumnSpan(6).Padding(10)
                        .Text("No hay movimientos registrados en este período.")
                        .FontSize(9).Italic().FontColor(Colors.Grey.Medium).AlignCenter();
                    return;
                }

                bool alt = false;
                foreach (var m in movimientos)
                {
                    var bg = alt ? "#F2F2F2" : "#FFFFFF";
                    alt = !alt;

                    table.Cell().Background(bg).Padding(5)
                        .Text(m.Fecha.ToString("dd/MM/yyyy HH:mm")).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(m.NombreCaja).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(m.NombreUsuario).FontSize(9);
                    table.Cell().Background(bg).Padding(5)
                        .Text(m.Tipo).FontSize(9)
                        .FontColor(m.Tipo == "Entrada" ? "#198754" : "#DC3545");
                    table.Cell().Background(bg).Padding(5)
                        .Text(fmt(m.Monto)).AlignRight().FontSize(9)
                        .FontColor(m.Tipo == "Entrada" ? "#198754" : "#DC3545");
                    table.Cell().Background(bg).Padding(5)
                        .Text(m.Concepto).FontSize(9);
                }

                // ── Fila de totales ──────────────────────────────────────────────
                table.Cell().ColumnSpan(4).Padding(5)
                    .Text("BALANCE:").Bold().AlignRight().FontSize(10);
                table.Cell().Padding(5)
                    .Text(fmt(entradas - salidas))
                    .Bold().AlignRight().FontSize(10).FontColor("#1F4E79");
                table.Cell().Padding(5).Text("");
            });
        });
    }
}

