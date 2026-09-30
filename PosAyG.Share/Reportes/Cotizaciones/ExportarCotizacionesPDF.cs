using PosAyG.Dominio.Entidades;
using PosAyG.Share.Ventas.Cotizaciones;
using PosAyG.Share.ViewsModels.Admin;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.Cotizaciones;

public class ExportarCotizacionesPDF : IDocument
{
    private readonly CotizacionesViewModel _cotizacion;
    private readonly SucursalesViewModel? _sucursal;

    public ExportarCotizacionesPDF(CotizacionesViewModel cotizacion, SucursalesViewModel? sucursal)
    {
        _cotizacion = cotizacion;
        _sucursal = sucursal;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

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
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.ConstantItem(90).Column(c =>
                {
                    if (!string.IsNullOrEmpty(_sucursal?.LogoBase64))
                    {
                        var base64Limpio = _sucursal.LogoBase64.Contains(",")
                        ? _sucursal.LogoBase64.Split(',')[1]
                        : _sucursal.LogoBase64;

                        var logoBytes = Convert.FromBase64String(base64Limpio);
                        c.Item().Width(45).Image(logoBytes);
                    }                                       
                });

                row.RelativeItem().Column(c =>
                {
                    c.Item().Text(_sucursal?.Nombre ?? "")
                        .FontSize(16).Bold().FontColor(Colors.Grey.Darken3);
                    c.Item().Text($"RNC: {_sucursal?.RNC ?? ""}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                    c.Item().Text(_sucursal?.Direccion ?? "")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                    c.Item().Text($"Tel: {_sucursal?.Telefono ?? ""}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                row.ConstantItem(170).Column(c =>
                {
                    c.Item().Background("#1F4E79").Padding(8).Column(inner =>
                    {
                        inner.Item().Text("COTIZACIÓN")
                            .FontSize(13).Bold().FontColor(Colors.White).AlignCenter();
                        inner.Item().Text(_cotizacion.Folio ?? "")
                            .FontSize(10).FontColor(Colors.White).AlignCenter();
                    });
                });
            });

            col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#2E75B6");
        });
    }

    void ComposeContent(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C", new System.Globalization.CultureInfo("es-DO"));

        container.Column(col =>
        {
            // ── Datos del cliente y fechas ───────────────────────────────────
            col.Item().PaddingVertical(12).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("CLIENTE").FontSize(8).FontColor(Colors.Grey.Medium).Bold();
                    c.Item().Text(_cotizacion.NombreCliente ?? "Consumidor Final")
                        .FontSize(12).Bold();
                });

                row.ConstantItem(140).Column(c =>
                {
                    c.Item().Text("FECHA DE EMISIÓN").FontSize(8).FontColor(Colors.Grey.Medium).Bold();
                    c.Item().Text(_cotizacion.FechaEmision.ToString("dd/MM/yyyy")).FontSize(11);
                });

                row.ConstantItem(140).Column(c =>
                {
                    c.Item().Text("VÁLIDA HASTA").FontSize(8).FontColor(Colors.Grey.Medium).Bold();
                    c.Item().Text(_cotizacion.FechaVencimiento.ToString("dd/MM/yyyy"))
                        .FontSize(11).Bold()
                        .FontColor(_cotizacion.FechaVencimiento < DateTime.Now ? "#DC3545" : "#198754");
                });
            });

            // ── Tabla de ítems ────────────────────────────────────────────────
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(4); // Producto
                    cols.RelativeColumn(1); // Cantidad
                    cols.RelativeColumn(2); // Precio unitario
                    cols.RelativeColumn(2); // Subtotal
                });

                table.Header(header =>
                {
                    void H(string text) => header.Cell()
                        .Background("#1F4E79").Padding(6)
                        .Text(text).Bold().FontColor(Colors.White).FontSize(9);

                    H("Producto");
                    H("Cant.");
                    H("Precio Unit.");
                    H("Subtotal");
                });

                bool alt = false;
                foreach (var item in _cotizacion.Detalles)
                {
                    var bg = alt ? "#F2F2F2" : "#FFFFFF";
                    alt = !alt;

                    table.Cell().Background(bg).Padding(6)
                        .Text(item.NombreProducto).FontSize(9);
                    table.Cell().Background(bg).Padding(6)
                        .Text(item.Cantidad.ToString()).AlignCenter().FontSize(9);
                    table.Cell().Background(bg).Padding(6)
                        .Text(fmt(item.PrecioUnitario)).AlignRight().FontSize(9);
                    table.Cell().Background(bg).Padding(6)
                        .Text(fmt(item.PrecioUnitario * item.Cantidad)).AlignRight().FontSize(9);
                }
            });

            // ── Totales ───────────────────────────────────────────────────────
            col.Item().PaddingTop(10).AlignRight().Width(220).Column(c =>
            {
                c.Item().Row(row =>
                {
                    row.RelativeItem().Text("Subtotal:").FontSize(10);
                    row.ConstantItem(100).AlignRight().Text(fmt(_cotizacion.SubTotal)).FontSize(10);
                });

                if (_cotizacion.Impuesto > 0)
                {
                    c.Item().Row(row =>
                    {
                        row.RelativeItem().Text("ITBIS:").FontSize(10);
                        row.ConstantItem(100).AlignRight().Text(fmt(_cotizacion.Impuesto)).FontSize(10);
                    });
                }

                if (_cotizacion.Descuento > 0)
                {
                    c.Item().Row(row =>
                    {
                        row.RelativeItem().Text("Descuento:").FontSize(10).FontColor("#DC3545");
                        row.ConstantItem(100).AlignRight()
                            .Text($"- {fmt(_cotizacion.Descuento)}").FontSize(10).FontColor("#DC3545");
                    });
                }

                c.Item().PaddingTop(4).BorderTop(1).BorderColor("#CCCCCC").PaddingTop(4).Row(row =>
                {
                    row.RelativeItem().Text("TOTAL:").FontSize(13).Bold();
                    row.ConstantItem(100).AlignRight()
                        .Text(fmt(_cotizacion.Total)).FontSize(13).Bold().FontColor("#198754");
                });
            });

            // ── Condiciones de pago y notas ──────────────────────────────────
            if (!string.IsNullOrEmpty(_cotizacion.CondicionesPago))
            {
                col.Item().PaddingTop(16).Column(c =>
                {
                    c.Item().Text("CONDICIONES DE PAGO").FontSize(8).FontColor(Colors.Grey.Medium).Bold();
                    c.Item().Text(_cotizacion.CondicionesPago).FontSize(9);
                });
            }

            if (!string.IsNullOrEmpty(_cotizacion.Notas))
            {
                col.Item().PaddingTop(8).Column(c =>
                {
                    c.Item().Text("NOTAS").FontSize(8).FontColor(Colors.Grey.Medium).Bold();
                    c.Item().Text(_cotizacion.Notas).FontSize(9).Italic();
                });
            }

            // ── Vigencia (aviso final) ────────────────────────────────────────
            col.Item().PaddingTop(20).Background("#FFF8E1").Padding(10).Text(x =>
            {                
                x.Span("Esta cotización tiene una validez de ").FontSize(9);
                x.Span($"{(_cotizacion.FechaVencimiento - _cotizacion.FechaEmision).Days} días").Bold().FontSize(9);
                x.Span(" a partir de la fecha de emisión. Precios sujetos a disponibilidad de inventario.").FontSize(9);
            });
        });
    }

    void ComposeFooter(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text(x =>
            {
                x.Span("Vendedor: ").FontSize(8).FontColor(Colors.Grey.Medium);
                x.Span(_cotizacion.NombreCliente ?? "").FontSize(8).FontColor(Colors.Grey.Medium);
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
