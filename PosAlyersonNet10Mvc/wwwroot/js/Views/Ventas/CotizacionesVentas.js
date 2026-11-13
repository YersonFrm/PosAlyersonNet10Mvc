// ═══════════════════════════════════════════════════════════════════════════
// COTIZACIONES ACEPTADAS dentro de NuevaVenta
// Botón #btnVerCotizaciones → modal con buscador → carga la elegida en el carrito.
// Depende de: carrito.js (cargarCotizacion), CONFIG_VENTAJQUERYCONFIRM_MD.
// ═══════════════════════════════════════════════════════════════════════════

$(document).on('click', '#btnVerCotizaciones', function () {
    abrirModalCotizaciones();
});

var vistaCotizacionesVenta;
var todasLasCotizaciones = []; // ← cache en memoria para filtrar sin volver a pedir al servidor

async function abrirModalCotizaciones() {

    estadoBoton('#btnVerCotizaciones', true, { textoCargando: 'Cotizando...' })

    vistaCotizacionesVenta = $.confirm({
        title: `<div class="d-flex align-items-start gap-2">
                    <div style="font-size:1.75rem; line-height:1;">📄</div>
                    <div class="text-start">
                        <h5 class="fw-bold mb-0">Cotizaciones Aceptadas</h5>
                        <span class="text-muted fs-4">Selecciona una cotización para cargarla al carrito</span>
                    </div>
            </div>`,
        ...CONFIG_VENTAJQUERYCONFIRM_MD,
        content: function () {
            var self = this;
            return $.get('Cotizaciones/AceptadasPorSucursal')
                .done(function (data) {
                    todasLasCotizaciones = data;
                    self.setContent(renderizarContenidoCotizaciones(data));
                })
                .fail(function () {
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>
                            Error al cargar las cotizaciones.
                        </div>`);
                });
        },
        buttons: {
            cerrar: {
                text: '✕ Cerrar',
                btnClass: 'btn-outline-danger',
                action: function ()
                {
                    estadoBoton('#btnVerCotizaciones', false)
                }
            }
        },
        onClose: function () {
                estadoBoton('#btnVerCotizaciones', false)
            }
        
    });
}

function renderizarContenidoCotizaciones(data) {
    return `
        <div class="mb-3">
            <div class="input-group">
                <span class="input-group-text">
                    <i class="ti ti-search"></i>
                </span>
                <input type="text"
                       id="buscadorCotizaciones"
                       class="form-control"
                       placeholder="Buscar por folio o cliente..."
                       autocomplete="off" />
            </div>
        </div>
        <div id="contenedorListaCotizaciones">
            ${renderizarListaCotizaciones(data)}
        </div>
    `;
}

function renderizarListaCotizaciones(data) {
    if (!data || !data.length) {
        return `<div class="text-center text-muted py-5">
                    <i class="ti ti-file-off" style="font-size:48px;"></i>
                    <p class="mb-0 mt-2">No se encontraron cotizaciones.</p>
                </div>`;
    }

    return data.map(c => `
        <div class="card mb-2 cotizacion-item" style="cursor:pointer;" data-id="${c.id}">
            <div class="card-body py-2 px-3 d-flex justify-content-between align-items-center">
                <div>
                    <span class="fw-bold">${c.folio}</span>
                    <span class="text-muted ms-2">${c.nombreCliente ?? 'Consumidor Final'}</span>
                    <br>
                    <small class="text-muted">
                        Emitida: ${new Date(c.fechaEmision).toLocaleDateString('es-DO')} ·
                        Vence: ${new Date(c.fechaVencimiento).toLocaleDateString('es-DO')}
                    </small>
                </div>
                <div class="text-end">
                    <span class="fw-bold text-success">
                        ${new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(c.total)}
                    </span>
                    <br>
                    <i class="ti ti-arrow-right text-primary"></i>
                </div>
            </div>
        </div>
    `).join('');
}

// ── Filtrado en vivo por folio o cliente ──────────────────────────────────────
$(document).on('input', '#buscadorCotizaciones', function () {
    const termino = $(this).val().toLowerCase().trim();

    const filtradas = !termino
        ? todasLasCotizaciones
        : todasLasCotizaciones.filter(c =>
            (c.folio ?? '').toLowerCase().includes(termino) ||
            (c.nombreCliente ?? '').toLowerCase().includes(termino)
        );

    $('#contenedorListaCotizaciones').html(renderizarListaCotizaciones(filtradas));
});

// ── Elegir una cotización → cargarla al carrito ───────────────────────────────
$(document).on('click', '.cotizacion-item', async function () {
    const cotizacionId = $(this).data('id');

    if (vistaCotizacionesVenta) {
        vistaCotizacionesVenta.close();
    }

    const alpineData = Alpine.$data(document.querySelector('[x-data]'));
    await alpineData.cargarCotizacion(cotizacionId);
    estadoBoton('#btnVerCotizaciones', false)
});