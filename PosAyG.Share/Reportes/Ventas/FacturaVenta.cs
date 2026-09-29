using PosAyG.Dominio.Querys.Ventas;
using PosAyG.Share.ViewsModels.Admin;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.Ventas;

public class FacturaVenta : IDocument
{
    private readonly VentasQuerys _venta;
    private readonly SucursalesViewModel _empresa;

    public FacturaVenta(VentasQuerys venta, SucursalesViewModel empresa)
    {
        _venta = venta;
        _empresa = empresa;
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

    // ── Header ────────────────────────────────────────────────────────────────
    void ComposeHeader(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                // Logo
                row.ConstantItem(90).Column(c =>
                {
                    if (_empresa.LogoBase64 != null)
                        c.Item().Width(80).Image(_empresa.LogoBase64);
                });

                // Datos empresa
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text(_empresa.Nombre)
                        .FontSize(16).Bold().FontColor(Colors.Grey.Darken3);

                    if (!string.IsNullOrEmpty(_empresa.Slogan))
                        c.Item().Text(_empresa.Slogan)
                            .FontSize(9).Italic().FontColor(Colors.Grey.Medium);

                    c.Item().Text($"RNC: {_empresa.RNC}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);

                    c.Item().Text(_empresa.Direccion)
                        .FontSize(9).FontColor(Colors.Grey.Darken1);

                    c.Item().Text($"Tel: {_empresa.Telefono}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);

                    if (!string.IsNullOrEmpty(_empresa.Email))
                        c.Item().Text(_empresa.Email)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                });

                // Caja de comprobante
                row.ConstantItem(170).Column(c =>
                {
                    c.Item().Background("#1F4E79").Padding(8).Column(inner =>
                    {
                        inner.Item().Text("FACTURA DE CONSUMO")
                            .FontSize(10).Bold().FontColor(Colors.White).AlignCenter();

                        inner.Item().Text($"No. {_venta.Folio}")
                            .FontSize(13).Bold().FontColor(Colors.White).AlignCenter();
                    });

                    c.Item().Border(1).BorderColor("#CCCCCC").Padding(6).Column(inner =>
                    {
                        // NCF
                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("NCF:").Bold().FontSize(9);
                            r.RelativeItem().Text(_venta.NCF ?? "N/A")
                                .FontSize(9).AlignRight();
                        });

                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Tipo:").Bold().FontSize(9);
                            r.RelativeItem().Text("B02 - Consumidor Final")
                                .FontSize(9).AlignRight();
                        });

                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Fecha:").Bold().FontSize(9);
                            r.RelativeItem().Text(_venta.Fecha.ToString("dd/MM/yyyy"))
                                .FontSize(9).AlignRight();
                        });

                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Hora:").Bold().FontSize(9);
                            r.RelativeItem().Text(_venta.Fecha.ToString("hh:mm tt"))
                                .FontSize(9).AlignRight();
                        });

                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Caja:").Bold().FontSize(9);
                            r.RelativeItem().Text(_venta.NombreCaja)
                                .FontSize(9).AlignRight();
                        });

                        inner.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Cajero:").Bold().FontSize(9);
                            r.RelativeItem().Text(_venta.NombreUsuario)
                                .FontSize(9).AlignRight();
                        });
                    });
                });
            });

            // Línea separadora
            col.Item().PaddingTop(8).LineHorizontal(1).LineColor("#2E75B6");
        });
    }

    // ── Content ───────────────────────────────────────────────────────────────
    void ComposeContent(IContainer container)
    {
        container.Column(col =>
        {
            // Datos cliente
            col.Item().PaddingVertical(8).Border(1).BorderColor("#CCCCCC")
                .Background("#F2F2F2").Padding(8).Row(row =>
                {
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text("CLIENTE").Bold().FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                        c.Item().Text(_venta.NombreCliente ?? "Consumidor Final")
                            .FontSize(11).Bold();
                    });

                    if (!string.IsNullOrEmpty(_venta.RncCedulaCliente))
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("RNC / CÉDULA").Bold().FontSize(8)
                                .FontColor(Colors.Grey.Medium);
                            c.Item().Text(_venta.RncCedulaCliente)
                                .FontSize(11).Bold();
                        });
                    }
                });

            // Tabla detalle
            col.Item().PaddingTop(10).Element(ComposeTablaDetalle);

            // Totales
            col.Item().PaddingTop(10).Element(ComposeTotales);

            // Método de pago
            col.Item().PaddingTop(8).Element(ComposeMetodoPago);

            // Nota legal
            col.Item().PaddingTop(15).Text(
                "Este documento es una Factura de Consumo (B02) emitida de acuerdo con " +
                "las disposiciones de la DGII de la República Dominicana.")
                .FontSize(8).Italic().FontColor(Colors.Grey.Medium).AlignCenter();
        });
    }

    // ── Tabla detalle ─────────────────────────────────────────────────────────
    void ComposeTablaDetalle(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C",
            new System.Globalization.CultureInfo("es-DO"));

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(4); // Producto
                cols.RelativeColumn(1); // Cantidad
                cols.RelativeColumn(2); // Precio unit.
                cols.RelativeColumn(1); // Desc.
                cols.RelativeColumn(1); // ITBIS
                cols.RelativeColumn(2); // Subtotal
            });

            table.Header(header =>
            {
                void H(string text) => header.Cell()
                    .Background("#1F4E79").Padding(5)
                    .Text(text).Bold().FontColor(Colors.White).FontSize(9);

                H("Producto");
                H("Cant.");
                H("Precio Unit.");
                H("Desc.");
                H("ITBIS");
                H("Subtotal");
            });

            bool alt = false;
            foreach (var d in _venta.DetalleVentas)
            {
                var bg = alt ? "#F2F2F2" : "#FFFFFF";
                alt = !alt;

                table.Cell().Background(bg).Padding(5)
                    .Text(d.Nombre).FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(d.Cantidad.ToString("N2")).AlignCenter().FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(fmt(d.PrecioUnitario)).AlignRight().FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(d.DescuentoLinea > 0 ? fmt(d.DescuentoLinea) : "-")
                    .AlignRight().FontSize(9);
                table.Cell().Background(bg).Padding(5)
                    .Text(d.MontoItbis > 0 ? fmt(d.MontoItbis) : "-")
                    .AlignRight().FontSize(9).FontColor("#0DCAF0");
                table.Cell().Background(bg).Padding(5)
                    .Text(fmt(d.Subtotal)).AlignRight().FontSize(9);
            }

            // Totales
            var totalItbis = _venta.DetalleVentas.Sum(x => x.MontoItbis);

            table.Cell().ColumnSpan(4).Padding(5)
                .Text("Subtotal:").Bold().AlignRight().FontSize(9);
            table.Cell().ColumnSpan(2).Padding(5)
                .Text(fmt(_venta.SubTotal)).Bold().AlignRight().FontSize(9);

            if (_venta.Descuento > 0)
            {
                table.Cell().ColumnSpan(4).Padding(5)
                    .Text("Descuento:").Bold().AlignRight().FontSize(9).FontColor("#DC3545");
                table.Cell().ColumnSpan(2).Padding(5)
                    .Text($"- {fmt(_venta.Descuento)}").Bold().AlignRight()
                    .FontSize(9).FontColor("#DC3545");
            }

            if (totalItbis > 0)
            {
                table.Cell().ColumnSpan(4).Padding(5)
                    .Text("ITBIS (18%):").Bold().AlignRight().FontSize(9).FontColor("#0DCAF0");
                table.Cell().ColumnSpan(2).Padding(5)
                    .Text(fmt(totalItbis)).Bold().AlignRight()
                    .FontSize(9).FontColor("#0DCAF0");
            }

            table.Cell().ColumnSpan(4).Padding(5)
                .Text("TOTAL:").Bold().AlignRight().FontSize(11).FontColor("#1F4E79");
            table.Cell().ColumnSpan(2).Padding(5)
                .Text(fmt(_venta.Total)).Bold().AlignRight()
                .FontSize(11).FontColor("#1F4E79");
        });
    }

    // ── Totales ───────────────────────────────────────────────────────────────
    void ComposeTotales(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C",
            new System.Globalization.CultureInfo("es-DO"));

        // Calcular ITBIS desde los detalles
        var totalSinItbis = _venta.Total / (1 + (_venta.Impuesto > 0
            ? _venta.Impuesto / _venta.Total : 0));
        var montoItbis = _venta.Impuesto;

        container.AlignRight().Column(col =>
        {
            void FilaTotal(string label, string valor,
                bool negrita = false, string color = "#000000")
            {
                col.Item().Width(250).Row(row =>
                {
                    row.RelativeItem().Text(label)
                        .Bold().FontSize(negrita ? 11 : 9).FontColor(color);
                    row.ConstantItem(100).Text(valor).AlignRight()
                        .FontSize(negrita ? 11 : 9).FontColor(color);
                });
            }

            FilaTotal("Subtotal:", fmt(_venta.SubTotal));

            if (_venta.Descuento > 0)
                FilaTotal("Descuento:", $"- {fmt(_venta.Descuento)}", color: "#DC3545");

            if (montoItbis > 0)
                FilaTotal($"ITBIS (18%):", fmt(montoItbis), color: "#0DCAF0");

            col.Item().Width(250).LineHorizontal(1).LineColor("#CCCCCC");

            FilaTotal("TOTAL:", fmt(_venta.Total), true, "#1F4E79");
        });
    }
    // ── Método de pago ────────────────────────────────────────────────────────
    void ComposeMetodoPago(IContainer container)
    {
        var fmt = (decimal val) => val.ToString("C", new System.Globalization.CultureInfo("es-DO"));

        container.Border(1).BorderColor("#CCCCCC").Background("#F2F2F2")
            .Padding(8).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("FORMA DE PAGO").Bold().FontSize(8)
                        .FontColor(Colors.Grey.Medium);
                    col.Item().Text(_venta.MetodoPago).Bold().FontSize(10);
                });

                if (_venta.MetodoPago == "Efectivo" || _venta.MetodoPago == "Mixto")
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("Efectivo recibido").FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                        col.Item().Text(fmt(_venta.MontoEfectivo)).Bold().FontSize(10);
                    });

                    if (_venta.Cambio > 0)
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Cambio").FontSize(8)
                                .FontColor(Colors.Grey.Medium);
                            col.Item().Text(fmt(_venta.Cambio)).Bold()
                                .FontSize(10).FontColor("#27AE60");
                        });
                    }
                }

                if (_venta.MetodoPago == "Tarjeta" || _venta.MetodoPago == "Mixto")
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("Tarjeta").FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                        col.Item().Text(fmt(_venta.MontoTarjeta)).Bold().FontSize(10);
                    });
                }
            });
    }

    // ── Footer ────────────────────────────────────────────────────────────────
    void ComposeFooter(IContainer container)
    {
        container.Column(col =>
        {
            col.Item().LineHorizontal(1).LineColor("#CCCCCC");
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text(x =>
                {
                    x.Span("Generado el: ").FontSize(8).FontColor(Colors.Grey.Medium);
                    x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))
                        .FontSize(8).FontColor(Colors.Grey.Medium);
                });

                row.RelativeItem().AlignCenter()
                    .Text("¡Gracias por su compra!").FontSize(9).Bold()
                    .FontColor("#2E75B6");

                row.RelativeItem().AlignRight().Text(x =>
                {
                    x.Span("Página ").FontSize(8).FontColor(Colors.Grey.Medium);
                    x.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                    x.Span(" de ").FontSize(8).FontColor(Colors.Grey.Medium);
                    x.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
        });
    }
}
