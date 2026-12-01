$(document).ready(function ()
{
    $("input").attr("autocomplete", "off");

    inicializarProducto();
    inicializarCalculos();

    const precioVenta = parseFloat($('#PrecioVenta').val());
    if (precioVenta > 0) {
        mostrarPrecios(precioVenta);
        calcularDescuento();
    }

    if (document.getElementById('SucursalesSeleccionadas')) {

        const sucursalIds = SucursalesSelect.getValue();
        const productoSucursalId = $("#ProductoSucursalIdHidden").val();

        if (sucursalIds && sucursalIds.length > 0 && productoSucursalId) {
            cargarProductosPorSucursalesYSeleccionar(sucursalIds, productoSucursalId);
        }
    }

});

function inicializarProducto()
{
    $('#ProductoSucursalId').on('change', function () {
        const id = $(this).val();
        if (!id) {
            $('#filaPrecioActual').hide();
            $('#filaPrecioDescuento').hide();
            $('#PrecioVenta').val('');
            return;
        }

        $.get('/Descuentos/ObtenerPrecioProducto', { id }, function (data) {
            $('#PrecioVenta').val(data.precioVenta);
            mostrarPrecios(data.precioVenta);
            calcularDescuento();
        });
    });

    $('#SucursalesSeleccionadas').on('change', function () {
        const id = $(this).val();
        if (!id) {
            ProductoSelect.clear();
            $('#filaPrecioActual').hide();
            $('#filaPrecioDescuento').hide();
            $('#PrecioVenta').val('');
            return;
        }
        
    });

    $('#ProductoSucursal').on('change', function () {
        const id = $(this).val();
        if (!id) {
            $('#filaPrecioActual').hide();
            $('#filaPrecioDescuento').hide();
            $('#PrecioVenta').val('');
            return;
        }

        $.get('/Descuentos/ObtenerPrecioProducto', { id }, function (data) {
            $('#PrecioVenta').val(data.precioVenta);
            mostrarPrecios(data.precioVenta);
            calcularDescuento();
        });
    });
}

function mostrarPrecios(precioVenta) {
    $('#precioActualVisible').val(formatear(precioVenta));
    $('#filaPrecioActual').show();
    $('#filaPrecioDescuento').show();
}

function inicializarCalculos() {
    // Cambio de tipo
    $('input[name="Tipo"]').on('change', function () {
        const tipo = $(this).val();
        $('#prefijoValor').text(tipo === 'Porcentaje' ? '%' : 'RD$');
        calcularDescuento();
    });

    // Cambio de valor
    $('#Valor').on('input', function () {
        calcularDescuento();
    });
}

function calcularDescuento() {
    const precioVenta = parseFloat($('#PrecioVenta').val()) || 0;
    const valor = parseFloat($('#Valor').val()) || 0;
    const tipo = $('input[name="Tipo"]:checked').val();

    if (!precioVenta || !valor) {
        $('#precioDescuentoVisible').val(formatear(0));
        return;
    }

    let precioConDescuento = 0;

    if (tipo === 'Porcentaje') {
        if (valor > 100) {
            $('#Valor').addClass('is-invalid');
            return;
        }
        precioConDescuento = precioVenta - (precioVenta * valor / 100);
    } else {
        if (valor >= precioVenta) {
            $('#Valor').addClass('is-invalid');
            return;
        }
        precioConDescuento = precioVenta - valor;
    }

    $('#Valor').removeClass('is-invalid');
    $('#precioDescuentoVisible').val(formatear(precioConDescuento));
    $('#PrecioConDescuento').val(precioConDescuento.toFixed(2));
}

$(document).on('click', '#btnGuardar_descuentos', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    btnGuardar_descuentos.start();
    try {
        await procesarGuardado(
            '#FormMantenimiento-Descuentos',
            '/Descuentos/Mantenimiento/',
            vistaDescuentos
        );
    } catch (e) {
    } finally {
        btnGuardar_descuentos.stop();
    }
});

$(document).on('click', '#btnCancelar_descuentos', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaDescuentos.close();
});

function formatear(valor)
{
    return new Intl.NumberFormat('es-DO', {
        style: 'currency', currency: 'DOP'
    }).format(valor ?? 0);
}

// ── TomSelect Sucursales (solo si tiene permiso) ───────────────────────────────
var SucursalesSelect = null;
var ProductoSelect = null;

if (document.getElementById('SucursalesSeleccionadas')) {

    SucursalesSelect = new TomSelect('#SucursalesSeleccionadas', {
        plugins: ['remove_button'],
        placeholder: 'Selecciona sucursales...',
        //dropdownParent: 'body',
        copyClassesToDropdown: true,
        create: false,
        onItemAdd: function ()
        {
            this.setTextboxValue('');
        },
        onChange: function (valores)
        {
            cargarProductosPorSucursalesYSeleccionar(valores, null);
        },
        render:
        {
            option: function (data, escape) {
                return `<div class="option d-flex align-items-center gap-2">
                            <i class="ti ti-building text-primary" style="font-size:12px;"></i>
                            <span>${escape(data.text)}</span>
                        </div>`;
            },
            no_results: function () {
                return `<div class="px-3 py-2 text-muted">
                            <i class="ti ti-search-off fs-5 me-1"></i>
                            No se encontraron resultados
                        </div>`;
            }
        }
    });

    // ← Inicializar TomSelect para productos (dinámico)
    ProductoSelect = new TomSelect('#ProductoSucursalId', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona primero una sucursal...',
        dropdownParent: 'body',
        create: false,
        onItemAdd: function () {
            this.setTextboxValue('');
            this.control_input.readOnly = true;
            this.control_input.style.caretColor = 'transparent';
        },
        onItemRemove: function () {
            this.control_input.readOnly = false;
            this.control_input.style.caretColor = '';
        },
        onChange: function (value) {
            //if (value) cargarPrecioProducto(value);
        },
        render: {
            optgroup_header: function (data, escape) {
                return `<div class="optgroup-header d-flex align-items-center gap-2 px-2 py-1
                                bg-primary-subtle text-primary fw-semibold">
                        <i class="ti ti-building" style="font-size:12px;"></i>
                        ${escape(data.label)}
                    </div>`;
            },
            option: function (data, escape) {
                const bloqueado = data.disabled;
                return `<div class="option d-flex align-items-center gap-2 ${bloqueado ? 'text-muted' : ''}">
                <i class="ti ti-package ${bloqueado ? '' : 'text-primary'}" style="font-size:12px;"></i>
                <span class="flex-grow-1">${escape(data.text)}</span>
                ${bloqueado ? '<span class="badge bg-warning-subtle text-warning" style="font-size:.65rem;">— 🏷️ Ya tiene descuento activo</span>' : ''}
            </div>`;
            },
            no_results: function () {
                return `<div class="px-3 py-2 text-muted">
                            <i class="ti ti-search-off fs-5 me-1"></i>
                            No se encontraron resultados
                        </div>`;
            }
        }
    });
}

var ProductoSelectNormal = new TomSelect('#ProductoSucursalId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona un producto...',
    dropdownParent: 'body',
    create: false,
    onItemAdd: function () {
        this.setTextboxValue('');
        this.control_input.readOnly = true;
        this.control_input.style.caretColor = 'transparent';
    },
    onItemRemove: function () {
        this.control_input.readOnly = false;
        this.control_input.style.caretColor = '';
    },
    onChange: function (value) {
        //if (value) cargarPrecioProducto(value);
    },
    render: {
        option: function (data, escape) {
            // ← Estilo diferente para deshabilitados
            if (data.disabled) {
                return `<div class="option d-flex align-items-center gap-2 text-muted">
                            <i class="ti ti-tag text-warning" style="font-size:12px;"></i>
                            <span>${escape(data.text)}</span>
                        </div>`;
            }
            return `<div class="option d-flex align-items-center gap-2">
                        <i class="ti ti-package text-primary" style="font-size:12px;"></i>
                        <span>${escape(data.text)}</span>
                    </div>`;
        },
        no_results: function () {
            return `<div class="px-3 py-2 text-muted">
                        <i class="ti ti-search-off fs-5 me-1"></i>
                        No se encontraron resultados
                    </div>`;
        }
    }
});


$(document).on('change', '#ProductoSucursalId', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    const id = $(this).val();




});

// ── Cargar productos por sucursales seleccionadas ─────────────────────────────

function cargarProductosPorSucursalesYSeleccionar(sucursalIds, productoSucursalIdSeleccionado) {
    // Sin sucursales: vaciar la lista (antes salía sin hacer nada y dejaba los productos viejos)
    if (!sucursalIds || sucursalIds.length === 0) {
        ProductoSelect.clear(true);
        ProductoSelect.clearOptions();
        return;
    }

    // Conserva la selección actual si sigue siendo válida tras recargar
    const mantener = productoSucursalIdSeleccionado || ProductoSelect.getValue();
    // En edición, el producto del propio descuento no debe salir bloqueado
    const propio = $("#ProductoSucursalIdHidden").val();

    const params = (Array.isArray(sucursalIds) ? sucursalIds : [sucursalIds])
        .map(id => `sucursalIds=${id}`).join('&');
    const extra = propio ? `&incluirProductoSucursalId=${propio}` : '';

    $.get(`/Descuentos/ProductosPorSucursales?${params}${extra}`, function (data) {
        ProductoSelect.clear(true);
        ProductoSelect.clearOptions();

        const grupos = {};
        data.forEach(p => {
            if (!grupos[p.sucursal]) grupos[p.sucursal] = [];
            grupos[p.sucursal].push(p);
        });

        Object.keys(grupos).forEach(sucursal => {
            ProductoSelect.addOptionGroup(sucursal, { label: sucursal });
            grupos[sucursal].forEach(p => {
                ProductoSelect.addOption({ ...p, optgroup: sucursal });   // conserva disabled
            });
        });

        ProductoSelect.refreshOptions(false);

        if (mantener && data.some(p => p.value === mantener)) {
            ProductoSelect.setValue(mantener, true);
        }
    }).fail(function () {
        ProductoSelect.clearOptions();   // si falla la carga, no dejar productos de una selección anterior
    });
}

