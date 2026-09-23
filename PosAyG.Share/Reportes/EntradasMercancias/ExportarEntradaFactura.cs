using PosAyG.Share.ViewsModels.Admin;
using PosAyG.Share.ViewsModels.Inventario;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PosAyG.Share.Reportes.EntradasMercancias;

public class ExportarEntradaFactura : IDocument
{
    private readonly EntradaMercanciaViewModel _entrada;
    private readonly SucursalesViewModel _empresa;

    public ExportarEntradaFactura(EntradaMercanciaViewModel entrada,
                                  SucursalesViewModel empresa)
    {
        _entrada = entrada;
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
        container.Row(row =>
        {
            // Logo
            row.ConstantItem(80).Column(col =>
            {
                if (_empresa.LogoBase64 != null)
                {
                    col.Item().Width(70).Image(_empresa.LogoBase64);
                }
            });

            // Datos empresa
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(_empresa.Nombre)
                    .FontSize(16).Bold().FontColor(Colors.Grey.Darken3);

                if (!string.IsNullOrEmpty(_empresa.Slogan))
                    col.Item().Text(_empresa.Slogan)
                        .FontSize(9).Italic().FontColor(Colors.Grey.Medium);

                col.Item().Text($"RNC: {_empresa.RNC}")
                    .FontSize(9).FontColor(Colors.Grey.Darken1);

                col.Item().Text(_empresa.Direccion)
                    .FontSize(9).FontColor(Colors.Grey.Darken1);

                col.Item().Text($"Tel: {_empresa.Telefono}")
                    .FontSize(9).FontColor(Colors.Grey.Darken1);

                if (!string.IsNullOrEmpty(_empresa.Email))
                    col.Item().Text(_empresa.Email)
                        .FontSize(9).FontColor(Colors.Grey.Darken1);
            });

            // Título factura
            row.ConstantItem(150).Column(col =>
            {
                col.Item().Background(Colors.Grey.Darken3).Padding(8).Column(inner =>
                {
                    inner.Item().Text("ENTRADA DE MERCANCÍA")
                        .FontSize(11).Bold().FontColor(Colors.White).AlignCenter();

                    inner.Item().Text($"# {_entrada.NumeroFactura}")
                        .FontSize(14).Bold().FontColor(Colors.White).AlignCenter();
                });

                col.Item().PaddingTop(5).Column(inner =>
                {
                    inner.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Fecha:").Bold();
                        r.RelativeItem().Text(_entrada.Fecha.ToString("dd/MM/yyyy")).AlignRight();
                    });

                    inner.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Estado:").Bold();
                        r.RelativeItem().Text(_entrada.Estado).AlignRight();
                    });

                    inner.Item().Row(r =>
                    {
                        r.RelativeItem().Text("Usuario:").Bold();
                        r.RelativeItem().Text(_entrada.NombreUsuario).AlignRight();

                    });
                });
            });
        });
    }

    // ── Content ───────────────────────────────────────────────────────────────
    void ComposeContent(IContainer container)
    {
        container.Column(col =>
        {
            // Datos proveedor
            col.Item().PaddingVertical(10).Border(1).BorderColor(Colors.Grey.Lighten2)
                .Padding(8).Column(inner =>
                {
                    inner.Item().Text("PROVEEDOR").Bold().FontSize(9)
                        .FontColor(Colors.Grey.Medium);
                    inner.Item().Text(_entrada.NombreProveedor).FontSize(11).Bold();
                    //inner.Item().Text("Yerson S.R.L").FontSize(11).Bold();
                });

            col.Item().PaddingTop(10).Element(ComposeTablaDetalle);

            // Observaciones
            if (!string.IsNullOrEmpty(_entrada.Observaciones))
            {
                col.Item().PaddingTop(10).Column(inner =>
                {
                    inner.Item().Text("Observaciones:").Bold();
                    inner.Item().Text(_entrada.Observaciones)
                        .FontColor(Colors.Grey.Darken1);
                });
            }
        });
    }

    // ── Tabla detalle ─────────────────────────────────────────────────────────
    void ComposeTablaDetalle(IContainer container)
    {
        container.Table(table =>
        {
            // Columnas
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(4); // Producto
                cols.RelativeColumn(1); // Cantidad
                cols.RelativeColumn(2); // Costo unitario
                cols.RelativeColumn(2); // Subtotal
            });

            // Encabezado
            table.Header(header =>
            {
                header.Cell().Background(Colors.Grey.Darken3).Padding(5)
                    .Text("Producto").Bold().FontColor(Colors.White);
                header.Cell().Background(Colors.Grey.Darken3).Padding(5)
                    .Text("Cantidad").Bold().FontColor(Colors.White).AlignCenter();
                header.Cell().Background(Colors.Grey.Darken3).Padding(5)
                    .Text("Costo Unit.").Bold().FontColor(Colors.White).AlignRight();
                header.Cell().Background(Colors.Grey.Darken3).Padding(5)
                    .Text("Subtotal").Bold().FontColor(Colors.White).AlignRight();
            });

            // Filas
            var fmt = (decimal val) => val.ToString("C", new System.Globalization.CultureInfo("es-DO"));
            bool alterno = false;


            if (_entrada.Detalles != null && _entrada.Detalles.Any())
                foreach (var detalle in _entrada.Detalles)
                {
                    var bg = alterno ? Colors.Grey.Lighten4 : Colors.White;
                    alterno = !alterno;

                    table.Cell().Background(bg).Padding(5).Text(detalle.NombreProducto);
                    table.Cell().Background(bg).Padding(5).Text(detalle.Cantidad.ToString("N2")).AlignCenter();
                    table.Cell().Background(bg).Padding(5).Text(fmt(detalle.CostoUnitario)).AlignRight();
                    table.Cell().Background(bg).Padding(5).Text(fmt(detalle.Subtotal)).AlignRight();
                }

            // Total
            table.Cell().ColumnSpan(3).Padding(5).AlignRight()
                .Text("TOTAL:").Bold().FontSize(11);
            table.Cell().Padding(5).AlignRight()
                .Text(fmt(_entrada.Total)).Bold().FontSize(11)
                .FontColor(Colors.Green.Darken2);
        });
    }

    // ── Footer ────────────────────────────────────────────────────────────────
    void ComposeFooter(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Text(x =>
            {
                x.Span("Generado el: ").FontColor(Colors.Grey.Medium);
                x.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontColor(Colors.Grey.Medium);
            });

            row.RelativeItem().AlignRight().Text(x =>
            {
                x.Span("Página ").FontColor(Colors.Grey.Medium);
                x.CurrentPageNumber().FontColor(Colors.Grey.Medium);
                x.Span(" de ").FontColor(Colors.Grey.Medium);
                x.TotalPages().FontColor(Colors.Grey.Medium);
            });
        });
    }
}
