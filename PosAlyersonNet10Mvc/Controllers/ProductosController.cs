using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PosAlyersonNet10Mvc.Helpers;
using PosAyG.Aplicacion.Helpers.Filtros;
using PosAyG.Aplicacion.Interfaz;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.ViewsModels.Inventario;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace PosAlyersonNet10Mvc.Controllers;

[Authorize]
[ControllerDisplayName("Productos", "Inventario", 1)]
public class ProductosController : BaseController
{
    private readonly IProductosApp _productosServicio;
    private readonly ICategoriasApp _categorias;
    private readonly IProveedoresApp _proveedores;
    private readonly ISucursalesApp _sucursalServicio;
    private readonly ISessionServicios _sessionServicio;
    public ProductosController(IProductosApp productos,
                               ICategoriasApp categorias,
                               IProveedoresApp proveedores,
                               ISucursalesApp empresas,
                               ISessionServicios servicios)
    {
        _productosServicio = productos;
        _categorias = categorias;
        _proveedores = proveedores;
        _sucursalServicio = empresas;
        _sessionServicio = servicios;
    }

    [HttpGet]
    public IActionResult Index() => 
        View();


    [HttpPost]
    public async Task<IActionResult> Todos(DtParameters dtParameters, Guid? sucursalId = null) =>
        Json(await _productosServicio.GetAllQueryProductoSucursaleAsync(dtParameters, sucursalId));


    [HttpGet]
    public async Task<IActionResult> TodosProveedores()
    {
        var proveedores = await _proveedores.GetAllActiveAsync();
        return Json(
            new
            {
                data = proveedores.ToSelectList(
                        text: p => $"{p.RazonSocial}",
                        value: p => p.Id.ToString(),
                        conIndice: true)
            });
    }


    [HttpGet]
    public async Task<IActionResult> TodosCategorias()
    {
        var categorias = await _categorias.GetAllActivoAsync();
        return Json(
            new
            {
                data = categorias
                .Where(x => x.PadreId != null)
                .ToSelectListAgrupado(
                        text: c => $"{c.Nombre}",
                        grupo: c => c.NombrePadre,
                        value: c => c.Id.ToString(),
                        conIndice: true)
            });
    }


    [HttpGet]
    public async Task<IActionResult> Mantenimiento(string param, Guid Id)
    {
        // ← Obtener configuración de la sucursal del usuario
        // para determinar si se cobra ITBIS y el porcentaje 
        // MOSTRAR SOLO LAS SUCURSALES ASIGNADAS
        var misSucursales = await _sucursalServicio.GetAllAsync();
        var miSucursalPrinicipal = misSucursales.FirstOrDefault(x => x.EsPrincipal)
            ?? misSucursales.FirstOrDefault();

        ViewBag.CobrarItbis = miSucursalPrinicipal?.CobrarItbis ?? false;
        ViewBag.PorcentajeItbis = miSucursalPrinicipal?.PorcentajeItbis ?? 18;

        var viewmodel = new ProductosViewModel()
        {
            Nombre = param,
            CodigoBarras = GenerarEAN13(),
            CodigoBarrasImagen = GenerarBytes(GenerarEAN13()),
            Itbis = miSucursalPrinicipal?.CobrarItbis == true ? miSucursalPrinicipal.PorcentajeItbis : 0,
            //ListaSucursales = sucursales.ToList(),
            SucursalesProducto = new List<ProductoSucursalesViewModel>()
        };

        if (Id != Guid.Empty)
        {
            viewmodel = await _productosServicio.GetProductoByIdAsync(Id);

            if (viewmodel == null)
            {
                return NotFound(new { mensaje = "El producto no existe o fue eliminado." });
            }           
        }

        viewmodel.ListaSucursales = misSucursales.ToList();

        viewmodel.SucursalesProducto = await _productosServicio
            .GetListProductoSucursaleByProductoId(Id);

        var categorias = await _categorias.GetAllActivoAsync();

        viewmodel.ListaCategorias = categorias
            .Where(x => x.PadreId != null)
            .ToSelectListAgrupado(
                        text: c => $"{c.Nombre}",
                        grupo: c => c.NombrePadre,
                        value: c => c.Id.ToString(),
                        conIndice: true);

        var proveedores = await _proveedores.GetAllActiveAsync();
        viewmodel.ListaProveedores = proveedores.ToSelectList(
            text: p => $"{p.RazonSocial}",
            value: p => p.Id.ToString(),
            conIndice: true);

        viewmodel.ListaUnidadMedida = EnumsSelectListItems.EnumToSelectList<ProductosUnidadMedidaEnum>();

        return View(viewmodel);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mantenimiento(ProductosViewModel viewmodel)
    {
        // ← Filtrar solo las sucursales marcadas
        var sucursalesJson = Request.Form["sucursalesJson"].ToString();

        if (!string.IsNullOrEmpty(sucursalesJson))
        {
            viewmodel.SucursalesProducto = System.Text.Json.JsonSerializer
                .Deserialize<List<ProductoSucursalesViewModel>>(sucursalesJson,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new();
        }

        if (viewmodel.Id == Guid.Empty)
        {
            var resultado = await _productosServicio.AddAsync(viewmodel);

            if (resultado.IsValid)
            {
                var productoCreado = await _productosServicio.GetByCodigoBarra(viewmodel.CodigoBarras);

                var data = new
                {
                    id = productoCreado.Id,
                    nombre = productoCreado.NombreProducto,
                    precioCompra = productoCreado.PrecioCompra,
                    stockActual = productoCreado.StockActual
                };

                return Json(new { success = true, mensaje = "Registro guardado correctamente", producto = data });
            }
            else
            {
                return CustomResponse(resultado);
            }
        }

        return CustomResponse(await _productosServicio.UpdateAsync(viewmodel));
    }


    [HttpGet]
    public IActionResult GenerarCodigoBarras(string? codigo = null)
    {
        try
        {
            codigo = string.IsNullOrWhiteSpace(codigo) ? GenerarEAN13() : codigo;

            if (codigo.Length != 13 || !codigo.All(char.IsDigit))
                return Json(new { imagen = (string?)null, error = "El código debe tener exactamente 13 dígitos numéricos." });

            // Validar dígito de control EAN-13
            if (!ValidarEAN13(codigo))
                return Json(new { imagen = (string?)null, error = "El código no es un EAN-13 válido. Verifica el dígito de control." });

            var imagen = Generar(codigo);
            return Json(new { codigo, imagen });
        }
        catch
        {
            return Json(new { imagen = (string?)null, error = "Código inválido para EAN-13." });
        }
    }


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Desactivar(Guid Id)
        => CustomResponse(await _productosServicio.InactivateProductoAsync(Id));


    [HttpDelete, ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(Guid Id)
        => CustomResponse(await _productosServicio.DeleteProductoAsync(Id));


    //[HttpGet]
    //public async Task<IActionResult> ExportarInventarioPdf(Guid? sucursalId = null)
    //{
    //    bool esReporteMultiple = false;

    //    var tienePermisoTodas = _sessionServicio.IsSuperAdmin
    //         || _sessionServicio.ObtenerSucursalesIdAsignadas().Count > 1;

    //    if (tienePermisoTodas)
    //    {
    //        if (!sucursalId.HasValue)
    //        {
    //            esReporteMultiple = true;
    //        }
    //    }

    //    var productos = await _productosServicio.ObtenerPorSucursales(sucursalId);
    //    var sucursales = await _sucursalServicio.GetAllAsync();

    //    QuestPDF.Settings.License = LicenseType.Community;
    //    var pdf = new ReporteInventarioDocumento(productos,
    //                                             esReporteMultiple ? sucursales : sucursales.Where(x => x.Id == sucursalId),
    //                                             esReporteMultiple).GeneratePdf();

    //    var nombreArchivo = esReporteMultiple
    //        ? $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-Todas-Sucursales.pdf"
    //        : $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-{sucursales?.First().Nombre}.pdf";

    //    return File(pdf, "application/pdf", nombreArchivo);
    //}


    //[HttpGet]
    //public async Task<IActionResult> ExportarInventarioExcel(Guid? sucursalId = null)
    //{
    //    bool esReporteMultiple = false;

    //    var tienePermisoTodas = _sessionServicio.IsSuperAdmin
    //         || _sessionServicio.ObtenerSucursalesIdAsignadas().Count > 1;

    //    if (tienePermisoTodas)
    //    {
    //        if (!sucursalId.HasValue)
    //        {
    //            esReporteMultiple = true;
    //        }
    //    }

    //    var productos = await _productosServicio.GetProductosBySucursalId(sucursalId);
    //    var sucursal = await _sucursalServicio.GetAllAsync();
    //    using var workbook = new XLWorkbook();

    //    if (esReporteMultiple)
    //    {
    //        // ← Dos hojas (Normal / Bajo) por cada sucursal
    //        var gruposPorSucursal = productos
    //            .GroupBy(x => x.NombreSucursal)
    //            .OrderBy(g => g.Key);

    //        foreach (var grupo in gruposPorSucursal)
    //        {
    //            var nombreSucursal = LimpiarNombreHoja(grupo.Key ?? "Sin sucursal");

    //            var normales = grupo
    //                .Where(x => x.StockActual > x.StockMinimo)
    //                .OrderBy(x => x.NombreProducto)
    //                .ToList();

    //            var bajos = grupo
    //                .Where(x => x.StockActual <= x.StockMinimo)
    //                .OrderBy(x => x.NombreProducto)
    //                .ToList();

    //            var wsNormal = workbook.Worksheets.Add($"{nombreSucursal} - Normal");
    //            AgregarEncabezadosInventario(wsNormal);
    //            AgregarFilasInventario(wsNormal, normales, 2);
    //            wsNormal.Columns().AdjustToContents();

    //            var wsBajo = workbook.Worksheets.Add($"{nombreSucursal} - Bajo");
    //            AgregarEncabezadosInventario(wsBajo);
    //            AgregarFilasInventario(wsBajo, bajos, 2, esBajo: true);
    //            wsBajo.Columns().AdjustToContents();
    //        }
    //    }
    //    else
    //    {
    //        // ── Hoja 1: Stock normal ──────────────────────────────────────────────
    //        var wsNormal = workbook.Worksheets.Add("Stock Normal");

    //        var normales = productos
    //            .Where(x => x.StockActual > x.StockMinimo)
    //            .OrderBy(x => x.NombreProducto)
    //            .ToList();
    //        AgregarEncabezadosInventario(wsNormal);
    //        AgregarFilasInventario(wsNormal, normales, 2);
    //        wsNormal.Columns().AdjustToContents();

    //        // ── Hoja 2: Stock bajo ────────────────────────────────────────────────
    //        var wsBajo = workbook.Worksheets.Add("Stock Bajo");
    //        var bajos = productos
    //            .Where(x => x.StockActual <= x.StockMinimo)
    //            .OrderBy(x => x.NombreProducto)
    //            .ToList();
    //        AgregarEncabezadosInventario(wsBajo);
    //        AgregarFilasInventario(wsBajo, bajos, 2, esBajo: true);
    //        wsBajo.Columns().AdjustToContents();
    //    }

    //    using var stream = new MemoryStream();
    //    workbook.SaveAs(stream);
    //    stream.Seek(0, SeekOrigin.Begin);

    //    var nombreArchivo = esReporteMultiple
    //        ? $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-Todas-Sucursales.xlsx"
    //        : $"{DateTime.Today:yyyy-MM-dd}-Reporte-Inventario-{sucursal?.FirstOrDefault()!.Nombre}.xlsx";

    //    return File(stream.ToArray(),
    //        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    //        nombreArchivo);
    //}


    [HttpGet]
    public async Task<IActionResult> VistaEtiquetas(Guid id)
    {
        var producto = await _productosServicio.GetProductoByIdAsync(id);

        if (producto is null) return NotFound();

        return View(producto);
    }


    //METODOS PRIVADOS
    private byte[] GenerarBytes(string contenido)
    {
        var writer = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.EAN_13,
            Options = new EncodingOptions
            {
                Width = 300,
                Height = 100,
                Margin = 10,
                PureBarcode = false
            }
        };

        var pixelData = writer.Write(contenido);

        using var bitmap = new SKBitmap(pixelData.Width, pixelData.Height);
        for (int y = 0; y < pixelData.Height; y++)
            for (int x = 0; x < pixelData.Width; x++)
            {
                var idx = (y * pixelData.Width + x) * 4;
                bitmap.SetPixel(x, y, new SKColor(
                    pixelData.Pixels[idx + 2],
                    pixelData.Pixels[idx + 1],
                    pixelData.Pixels[idx + 0]
                ));
            }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
    private string Generar(string contenido)
    {
        var bytes = GenerarBytes(contenido);
        return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
    }
    private string GenerarEAN13()
    {
        var random = new Random();

        // 12 dígitos aleatorios (el 13ro es el dígito de control)
        var digitos = Enumerable.Range(0, 12)
            .Select(_ => random.Next(0, 9))
            .ToArray();

        // Calcular dígito de control
        var suma = digitos
            .Select((d, i) => i % 2 == 0 ? d : d * 3)
            .Sum();

        var digitoControl = (10 - (suma % 10)) % 10;

        return string.Concat(digitos) + digitoControl;
    }
    private bool ValidarEAN13(string codigo)
    {
        if (codigo.Length != 13 || !codigo.All(char.IsDigit)) return false;

        var digitos = codigo.Select(c => int.Parse(c.ToString())).ToArray();
        var suma = digitos.Take(12)
            .Select((d, i) => i % 2 == 0 ? d : d * 3)
            .Sum();

        var digitoControl = (10 - (suma % 10)) % 10;
        return digitoControl == digitos[12];
    }

    // ← Excel no permite ciertos caracteres ni nombres de hoja > 31 caracteres
    private string LimpiarNombreHoja(string nombre)
    {
        var invalidos = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        foreach (var c in invalidos)
            nombre = nombre.Replace(c, '-');

        return nombre.Length > 25 ? nombre[..25] : nombre;
    }
    private void AgregarEncabezadosInventario(IXLWorksheet ws)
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
    private void AgregarFilasInventario(IXLWorksheet ws,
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
