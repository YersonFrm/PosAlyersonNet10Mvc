var ClienteId = null;

$(document).ready(function () {
    $("input").attr("autocomplete", "off");
    inicializarUsuarioSelect();
});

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
            '/Cotizaciones/Mantenimiento/',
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

function inicializarUsuarioSelect() {
    ClienteId = new TomSelect('#ClienteId', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona una opción...',
        create: true,
        createFilter: function (input) {
            var resultados = Object.values(this.options).filter(opt =>
                opt.text.toLowerCase().includes(input.toLowerCase())
            );
            return resultados.length === 0;
        },
        onItemRemove: function () {
            this.control_input.readOnly = false;
            this.control_input.style.caretColor = '';
        },
        render: {
            option: function (data, escape) {
                return `<div class="option d-flex align-items-center gap-2">
                            <i class="ti ti-chevron-right text-primary" style="font-size:12px;"></i>
                            <span>${escape(data.text)}</span>
                        </div>`;
            },
            no_results: function () {
                return `<div class="px-3 py-2">
                            <div class="d-flex align-items-center gap-2 text-muted">
                                <i class="ti ti-search-off fs-5"></i>
                                <span>No se encontraron resultados</span>
                            </div>
                        </div>`;
            },
            loading: function () {
                return `<div class="px-3 py-2">
                            <div class="d-flex align-items-center gap-2 text-muted">
                                <i class="ti ti-loader-2 fs-5"></i>
                                <span>Buscando...</span>
                            </div>
                        </div>`;
            },
            option_create: function (data, escape) {
                return `<div class="create d-flex align-items-center gap-2 px-3 py-2 mt-1 mx-2 mb-1 rounded-3 bg-success-subtle border border-success-subtle">
                            <div class="d-flex align-items-center justify-content-center rounded-circle bg-success-subtle"
                                 style="width:22px;height:22px;min-width:22px;">
                                <i class="ti ti-circle-plus text-success" style="font-size:12px;"></i>
                            </div>
                            <span class="text-muted fw-bold">Agregar:</span>
                            <span class="fw-semibold text-success">${escape(data.input)}</span>
                        </div>`;
            }
        }
    });
}