// ── Estado del detalle ────────────────────────────────────────────────────────
var detalles = [];

$(document).ready(function () {
    $("input").attr("autocomplete", "off");
    inicializarBuscadorProducto();
    cargarDetallesExistentes();
});

// ── TomSelect Proveedor ───────────────────────────────────────────────────────
var ProveedorSelect = new TomSelect('#ProveedorId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona un proveedor...',
    //dropdownParent: 'body',
    copyClassesToDropdown: true,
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
    render: {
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
        //dropdownParent: 'body',
        copyClassesToDropdown: true,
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
        render: {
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

// ── Cargar detalles existentes (modo edición) ─────────────────────────────────
function cargarDetallesExistentes()
{
    if (typeof detallesIniciales === 'undefined' || !detallesIniciales.length) return;

    detallesIniciales.forEach(d =>
    {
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

// ── Buscador de productos ─────────────────────────────────────────────────────
function inicializarBuscadorProducto() {
    let timeout = null;

    $('#buscadorProducto').on('input', function () {
        const q = $(this).val().trim();
        clearTimeout(timeout);

        if (q.length < 2) {
            $('#resultadosProducto').hide().empty();
            return;
        }

        const SucursalId = $("#SucursalId").val();
        timeout = setTimeout(function () {
            $.get('/EntradasMercancia/BuscarProducto', { param: q, sucuralId: SucursalId }, function (data) {
                const $res = $('#resultadosProducto').empty();

                if (!data.success) {
                    $res.append(`<div class="p-2 d-flex align-items-center gap-2 text-primary"
                                 style="cursor:pointer;">
                                <i class="bi bi-plus-circle-fill"></i>
                                <span>Debe"<strong>Seleccionar una sucursal</strong>"</span>
                            </div>`);                    
                }

                else if (!data.data.length) {
                    $res.append(`<div class="p-2 d-flex align-items-center gap-2 text-primary resultado-agregar-producto"
                                 style="cursor:pointer;">
                                <i class="bi bi-plus-circle-fill"></i>
                                <span>Agregar "<strong>${q}</strong>"</span>
                            </div>`);
                }
                else {
                    data.data.forEach(p => {
                                const sinStock   = p.stockActual <= 0;
                                const claseStock = sinStock ? 'bg-danger-subtle text-danger' : 'bg-light text-muted border';

                                $res.append(`
                                    <div class="resultado-producto"
                                         data-id="${escaparHtml(p.id)}"
                                         data-nombre="${escaparHtml(p.nombreProducto)}"
                                         data-costo="${escaparHtml(p.precioCompra)}"
                                         data-stock="${escaparHtml(p.stockActual)}">
                                        <div style="min-width:0;">
                                            <span class="fw-semibold d-block text-truncate">${escaparHtml(p.nombreProducto)}</span>
                                            <small class="text-muted">${escaparHtml(p.codigoBarras || 'Sin código')}</small>
                                        </div>
                                        <div class="text-end flex-shrink-0">
                                            <span class="fw-bold text-success d-block">${formatear(p.precioCompra)}</span>
                                            <span class="badge ${claseStock}" style="font-size:.65rem;">Stock ${escaparHtml(p.stockActual)}</span>
                                        </div>
                                    </div>`);
                            });
                }
                $res.show();
            });
        }, 400);
    });

    /**
 * Escapa texto para insertarlo en HTML o en atributos (&, <, >, " y ').
 * @param {*} valor - Valor a escapar.
 * @returns {string}
 */
    function escaparHtml(valor) {
        return String(valor ?? '')
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }

    // Seleccionar producto
    $(document).on('click', '.resultado-producto', function () {
        const producto = {
            productoId: $(this).data('id'),
            nombre: $(this).data('nombre'),
            cantidad: 1,
            costoUnitario: $(this).data('costo'),
            subtotal: $(this).data('costo')
        };

        // Verificar si ya existe
        const existe = detalles.find(d => d.productoId === producto.productoId);
        if (existe) {
            existe.cantidad++;
            existe.subtotal = existe.cantidad * existe.costoUnitario;
            refrescarTabla();
        } else {
            detalles.push(producto);
            agregarFilaDetalle(producto);
        }

        recalcularTotal();
        $('#buscadorProducto').val('');
        $('#resultadosProducto').hide().empty();
    });

    // Cerrar resultados al hacer clic fuera
    $(document).on('click', function (e) {
        if (!$(e.target).closest('#buscadorProducto, #resultadosProducto').length) {
            $('#resultadosProducto').hide();
        }
    });
}

// ── Agregar fila a la tabla ───────────────────────────────────────────────────
function agregarFilaDetalle(d) {

    const index = detalles.indexOf(d);
    const estado = $("#Estado").val() === "Confirmada";

    $('#tbDetalleBody').append(`
        <tr data-index="${index}">
            <td>${d.nombre}</td>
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
$(document).on('click', '.btnEliminarDetalle', function () {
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

// ── Agregar producto no encontrado ──────────────────────────────────────────────────────────────────

$(document).on('click', '.resultado-agregar-producto', async function () {
    $('#resultadosProducto').hide().empty();
    $('#buscadorProducto').val();
    await abrirFormularioProducto();
});

var vistaProductos;
async function abrirFormularioProducto() {
    return new Promise((resolve, reject) => {
        vistaProductos = $.confirm({
            title: '',
            ...CONFIG_VENTAJQUERYCONFIRM,
            columnClass: 'col-md-8 col-lg-7',
            content: function () {
                var self = this;
                return $.ajax({
                    url: '/Productos/Mantenimiento/',
                    method: 'GET',
                    data: { param: $('#buscadorProducto').val() }
                }).done(function (response) {
                    $('.jconfirm-buttons').hide();
                    self.setContent(response);
                    resolve();
                }).fail(function (xhr) {
                    let mensaje = "Ocurrió un error inesperado.";
                    try {
                        const json = JSON.parse(xhr.responseText);
                        if (json.mensaje) mensaje = json.mensaje;
                    } catch (e) { }
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>${mensaje}
                        </div>`);
                    resolve();
                });
            },
            buttons: {},
            onClose: function () {
                reject();
            }
        });

        // Escuchar el evento del guardado exitoso
        $(document).one('productoGuardado', function (e, producto) {
            vistaProductos.close();
            if (producto) {
                const detalle = {
                    productoId: producto.id,
                    nombre: producto.nombre,
                    cantidad: 1,
                    costoUnitario: producto.precioCompra,
                    subtotal: producto.precioCompra
                };
                detalles.push(detalle);
                agregarFilaDetalle(detalle);
                recalcularTotal();
            }
        });
    });
}

// ── Helper formato moneda ─────────────────────────────────────────────────────
function formatear(valor) {
    return new Intl.NumberFormat('es-DO', {
        style: 'currency',
        currency: 'DOP'
    }).format(valor ?? 0);
}