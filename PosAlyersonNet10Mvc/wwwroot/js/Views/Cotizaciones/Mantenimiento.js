$(document).on('click', '#btnGuardar_cotizaciones', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    const alpineData = Alpine.$data(document.querySelector('[x-data]'));

    if (!alpineData.items.length) {
        MensajeVentanaAdvertencia('Agrega al menos un producto a la cotización.');
        return;
    }

    // ← Generar inputs hidden indexados para binding automático
    const $contenedor = $('#contenedorDetallesHidden').empty();

    alpineData.items.forEach((item, index) => {
        $contenedor.append(`
            <input type="hidden" name="Detalles[${index}].ProductoSucursalId" value="${item.productoSucursalId}" />
            <input type="hidden" name="Detalles[${index}].ProductoId" value="${item.productoId}" />
            <input type="hidden" name="Detalles[${index}].NombreProducto" value="${item.nombre}" />
            <input type="hidden" name="Detalles[${index}].Cantidad" value="${item.cantidad}" />
            <input type="hidden" name="Detalles[${index}].PrecioUnitario" value="${item.precioUnitario}" />
            <input type="hidden" name="Detalles[${index}].DescuentoLinea" value="0" />
            <input type="hidden" name="Detalles[${index}].Itbis" value="${item.itbis}" />
            <input type="hidden" name="Detalles[${index}].MontoItbis" value="${item.montoItbis}" />
            <input type="hidden" name="Detalles[${index}].SubTotal" value="${item.precioUnitario * item.cantidad}" />
        `);
    });

    btnGuardar_cotizaciones.start();    
    try
    {
        await procesarGuardado(
            '#FormMantenimiento-Cotizaciones',
            '/Ventas/Cotizaciones/Mantenimiento/',
            vistaCotizaciones
        );
    }
    catch (e)
    {
    }
    finally
    {
        btnGuardar_cotizaciones.stop();
    }
});

$(document).on('click', '#btnCancelar_cotizaciones', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaCotizaciones.close();
});