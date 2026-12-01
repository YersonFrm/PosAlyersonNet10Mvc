// ── Estado del detalle ────────────────────────────────────────────────────────
var detalles = [];

$(document).ready(function () {
    $("input").attr("autocomplete", "off");
    cargarDetallesExistentes();
});

// ── TomSelect Proveedor ───────────────────────────────────────────────────────
var ProveedorSelect = new TomSelect('#ProveedorId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona un proveedor...',
    dropdownParent: 'body',
    copyClassesToDropdown: true,
    create: false,
    preload: 'focus',            // carga la lista una vez, al abrir el select
    shouldLoad: () => false,     // sin petición por tecla: se filtra en memoria
    load: function (query, callback) {
        $.ajax({
            type: 'GET',
            url: '/Catalogos/GetAllProveedores',   // el mismo endpoint de hoy
            cache: false,
            success: (data) => callback(data.data),
            error: () => callback()               // siempre responder, o el spinner queda pegado
        });
    },
    onItemAdd: function () {
        this.setTextboxValue('');
        this.control_input.readOnly = true;
        this.control_input.style.caretColor = 'transparent';
    },
    onItemRemove: function () {
        this.control_input.readOnly = false;
        this.control_input.style.caretColor = '';
    },
    render: {
        loading: function () {
            return `<div class="px-3 py-2">
                        <div class="d-flex align-items-center gap-2 text-muted">
                            <i class="ti ti-loader-2 fs-5"></i>
                            <span>Buscando...</span>
                        </div>
                    </div>`;
        },
        option: function (data, escape) {
            return `<div class="option d-flex align-items-center gap-2">
                        <i class="ti ti-building text-primary" style="font-size:12px;"></i>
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
        }
    }
});

if (esSuperAdmin || tieneMasUnaSucursal) {
    // ── TomSelect Sucursal ───────────────────────────────────────────────────────
    var SucursalSelect = new TomSelect('#SucursalId', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona una sucursal...',
        dropdownParent: 'body',
        copyClassesToDropdown: true,
        create: false,
        preload: 'focus',            // carga la lista una vez, al abrir el select
        shouldLoad: () => false,     // sin petición por tecla: se filtra en memoria
        load: function (query, callback) {
            $.ajax({
                type: 'GET',
                url: '/Catalogos/GetAllSucursales',
                cache: false,
                success: (data) => callback(data.data),
                error: () => callback()               // siempre responder, o el spinner queda pegado
            });
        },
        onChange: function () {
            sucursalCambiada();
        },
        onItemAdd: function () {
            this.setTextboxValue('');
            this.control_input.readOnly = true;
            this.control_input.style.caretColor = 'transparent';
        },
        onItemRemove: function () {
            this.control_input.readOnly = false;
            this.control_input.style.caretColor = '';
        },
        render: {
            loading: function () {
                return `<div class="px-3 py-2">
                        <div class="d-flex align-items-center gap-2 text-muted">
                            <i class="ti ti-loader-2 fs-5"></i>
                            <span>Buscando...</span>
                        </div>
                    </div>`;
            },
            option: function (data, escape) {
                return `<div class="option d-flex align-items-center gap-2">
                        <i class="ti ti-building text-primary" style="font-size:12px;"></i>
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
            }
        }
    });
}

// ── Cambio de sucursal ────────────────────────────────────────────────────────
// Los productos del detalle pertenecen a la sucursal elegida: al cambiarla se
// vacía el detalle (igual que en Cotizaciones) y se avisa al buscador.
function sucursalCambiada() {
    detalles = [];
    refrescarTabla();
    window.dispatchEvent(new Event('buscador-sucursal-cambiada'));
}

// ── Cargar detalles existentes (modo edición) ─────────────────────────────────
function cargarDetallesExistentes() {
    if (typeof detallesIniciales === 'undefined' || !detallesIniciales.length) return;

    detallesIniciales.forEach(d => {
        const detalle = {
            productoId: d.ProductoId,
            nombre: d.NombreProducto,
            cantidad: d.Cantidad,
            costoUnitario: d.CostoUnitario,
            subtotal: d.Subtotal
        };
        detalles.push(detalle);
        agregarFilaDetalle(detalle);
    });

    recalcularTotal();
}

// ── Buscador de productos (lo llama el componente _BuscadorProductos) ─────────
function agregarProductoEntrada(p) {
    const existe = detalles.find(d => d.productoId === p.productoId);

    if (existe) {
        existe.cantidad++;
        existe.subtotal = existe.cantidad * existe.costoUnitario;
        refrescarTabla();
    } else {
        const producto = {
            productoId: p.productoId,        // productoId, no id (id es el ProductoSucursalId)
            nombre: p.nombre,
            cantidad: 1,
            costoUnitario: p.precioCompra,
            subtotal: p.precioCompra
        };
        detalles.push(producto);
        agregarFilaDetalle(producto);
    }

    recalcularTotal();
}

// ── Agregar fila a la tabla ───────────────────────────────────────────────────
function agregarFilaDetalle(d) {

    const index = detalles.indexOf(d);
    const estado = $("#Estado").val() === "Confirmada";
    const nombre = typeof escaparHtml === 'function' ? escaparHtml(d.nombre) : d.nombre;

    $('#tbDetalleBody').append(`
        <tr data-index="${index}">
            <td>${nombre}</td>
            <td>
                <input type="number"
                       class="form-control form-control-sm text-center inputCantidad"
                       value="${d.cantidad}"
                       min="1"
                       style="width:80px;"
                       ${estado ? 'readonly' : ''} />
            </td>
            <td>
                <input type="number"
                       class="form-control form-control-sm text-end inputCosto"
                       value="${d.costoUnitario}"
                       min="0"
                       style="width:110px;"
                       ${estado ? 'readonly' : ''} />
            </td>
            <td class="text-end fw-semibold tdSubtotal">${formatear(d.subtotal)}</td>

            <td class="text-center">
                    ${estado ? '' : `<button type="button" class="btn btn-sm btn-soft-danger btnEliminarDetalle">
                    <i class="ti ti-trash"></i>
                </button>`}
            </td>

        </tr>`);
}

// ── Refrescar tabla completa ──────────────────────────────────────────────────
function refrescarTabla() {
    $('#tbDetalleBody').empty();
    detalles.forEach(d => agregarFilaDetalle(d));
    recalcularTotal();
}

// ── Cambio de cantidad ────────────────────────────────────────────────────────
$(document).on('change', '.inputCantidad', function () {
    const index = $(this).closest('tr').data('index');
    const cantidad = parseFloat($(this).val()) || 1;
    detalles[index].cantidad = cantidad;
    detalles[index].subtotal = cantidad * detalles[index].costoUnitario;
    $(this).closest('tr').find('.tdSubtotal').text(formatear(detalles[index].subtotal));
    recalcularTotal();
});

// ── Cambio de costo ───────────────────────────────────────────────────────────
$(document).on('change', '.inputCosto', function () {
    const index = $(this).closest('tr').data('index');
    const costo = parseFloat($(this).val()) || 0;
    detalles[index].costoUnitario = costo;
    detalles[index].subtotal = detalles[index].cantidad * costo;
    $(this).closest('tr').find('.tdSubtotal').text(formatear(detalles[index].subtotal));
    recalcularTotal();
});

// ── Eliminar fila ─────────────────────────────────────────────────────────────
// stopImmediatePropagation: este script se vuelve a ejecutar cada vez que se abre el modal
// y los handlers de document se acumulan; sin esto un clic borraría varias filas.
$(document).on('click', '.btnEliminarDetalle', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    const index = $(this).closest('tr').data('index');
    detalles.splice(index, 1);
    refrescarTabla();
});

// ── Recalcular total ──────────────────────────────────────────────────────────
function recalcularTotal() {
    const total = detalles.reduce((acc, d) => acc + d.subtotal, 0);
    $('#totalEntrada').text(formatear(total));
}

// ── Guardar ───────────────────────────────────────────────────────────────────
$(document).on('click', '#btnGuardar_entradasmercancia', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    if (!detalles.length) {
        $('#errorDetalle').show();
        return;
    }
    $('#errorDetalle').hide();

    // Serializar detalles en el hidden
    $('#detallesJson').val(JSON.stringify(detalles));

    btnGuardar_entradasmercancia.start();
    try {
        await procesarGuardado(
            '#FormMantenimiento-EntradasMercancia',
            '/EntradasMercancia/Mantenimiento/',
            vistaEntradas
        );
    } catch (e) {
    } finally {
        btnGuardar_entradasmercancia.stop();
    }
});


// ── Cancelar ──────────────────────────────────────────────────────────────────
$(document).on('click', '#btnCancelar_entradasmercancia', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaEntradas.close();
});

// ── Helper formato moneda ─────────────────────────────────────────────────────
function formatear(valor) {
    return new Intl.NumberFormat('es-DO', {
        style: 'currency',
        currency: 'DOP'
    }).format(valor ?? 0);
}
