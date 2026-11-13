// ─── Agregar en NuevaVenta.cshtml dentro de @section Scripts ─────────────────

// ─── BOTÓN EN LA VISTA ────────────────────────────────────────────────────────
// Agregar este botón en NuevaVenta.cshtml donde prefieras (navbar, toolbar, etc.)
//
// <button type="button" id="btnMovimientoCaja" class="btn btn-outline-secondary">
//     <i class="bi bi-cash-stack"></i> Movimiento de Caja
// </button>

// ─── JS ───────────────────────────────────────────────────────────────────────
$('#btnRegistroMovimientos').on('click', function () {
    mostrarModalMovimiento();
});

function mostrarModalMovimiento() {

    estadoBoton('#btnRegistroMovimientos', true, { textoCargando: 'Cargando...' })

    $.confirm({
        title: false,
        closeIcon: true,
        backgroundDismiss: false,
        typeAnimated: true,
        columnClass: 'col-md-4 col-md-offset-4',
        content: `
            <div class="py-1">
                <div class="d-flex align-items-start gap-2 mb-1">
                    <div style="font-size:1.75rem; line-height:1;">💰</div>
                    <div>
                        <h5 class="fw-bold mb-0">Movimiento de Caja</h5>
                        <span class="text-muted fs-8">Registro de entrada o salida de efectivo</span>
                    </div>
                </div>
                <hr class="my-3">
                <!-- Tipo de movimiento -->
                <div class="mb-3">
                    <small class="text-muted d-block fw-semibold text-uppercase mb-2" style="font-size:0.7rem; letter-spacing:0.5px;">
                        Tipo de movimiento
                    </small>
                    <div class="row g-2">
                        <div class="col-6">
                            <input class="form-check-input d-none"
                                   type="radio"
                                   name="tipoMovimiento"
                                   id="tipoEntrada"
                                   value="Entrada"
                                   checked />
                            <label class="d-block border rounded-3 p-3 text-center"
                                   for="tipoEntrada"
                                   style="cursor:pointer;">
                                <div class="fs-4 mb-1">➕</div>
                                <span class="text-success fw-bold d-block">Entrada</span>
                                <small class="text-muted">Dinero que entra</small>
                            </label>
                        </div>
                        <div class="col-6">
                            <input class="form-check-input d-none"
                                   type="radio"
                                   name="tipoMovimiento"
                                   id="tipoSalida"
                                   value="Salida" />
                            <label class="d-block border rounded-3 p-3 text-center"
                                   for="tipoSalida"
                                   style="cursor:pointer;">
                                <div class="fs-4 mb-1">➖</div>
                                <span class="text-danger fw-bold d-block">Salida</span>
                                <small class="text-muted">Dinero que sale</small>
                            </label>
                        </div>
                    </div>
                </div>

                <!-- Monto -->
                <div class="mb-3">
                    <small class="text-muted d-block fw-semibold text-uppercase mb-1" style="font-size:0.7rem; letter-spacing:0.5px;">
                        Monto
                    </small>
                    <div class="input-group input-group-lg">
                        <span class="input-group-text">RD$</span>
                        <input type="text"
                               autocomplete="off"
                               id="montoMovimiento"
                               class="form-control"
                               placeholder="0.00"
                               data-mask-format="currency" />
                    </div>
                    <div id="errorMonto" class="text-danger fs-6 mt-1" style="display:none;">
                        El monto debe ser mayor a cero.
                    </div>
                </div>

                <!-- Concepto -->
                <div class="mb-2">
                    <small class="text-muted d-block fw-semibold text-uppercase mb-1" style="font-size:0.7rem; letter-spacing:0.5px;">
                        Concepto <span class="text-danger">*</span>
                    </small>
                    <textarea
                           autocomplete="off"
                           id="conceptoMovimiento"
                           class="form-control"
                           placeholder="Ej. Fondo adicional, Pago de servicios..."
                           maxlength="255"
                           rows="3"></textarea>
                    <div id="errorConcepto" class="text-danger fs-6 mt-1" style="display:none;">
                        El concepto es requerido.
                    </div>
                </div>

            </div>
        `,
        onContentReady: function () {
            setTimeout(function () {
                // Aplicar máscara al monto
                document.querySelectorAll('#montoMovimiento[data-mask-format]').forEach(function (el) {
                    Inputmask(el.getAttribute('data-mask-format')).mask(el);
                });

                // Resaltar label del radio seleccionado
                $('input[name="tipoMovimiento"]').on('change', function () {
                    $('input[name="tipoMovimiento"]').each(function () {
                        const label = $('label[for="' + $(this).attr('id') + '"]');
                        if ($(this).is(':checked')) {
                            label.addClass('border-dark bg-light');
                        } else {
                            label.removeClass('border-dark bg-light');
                        }
                    });
                });

                // Activar estilo inicial en Entrada
                $('label[for="tipoEntrada"]').addClass('border-dark bg-light');
                $('#montoMovimiento').focus();
            }, 300);

            // Enter en concepto → confirmar
            $('#conceptoMovimiento').on('keydown', function (e) {
                if (e.key === 'Enter')
                    $('.jconfirm-buttons .btn-success').trigger('click');
            });
        },
        buttons: {
            registrar: {
                text: '💾 Registrar',
                btnClass: 'btn-success',
                action: function () {
                    const tipo = $('input[name="tipoMovimiento"]:checked').val();

                    const valorRaw = $('#montoMovimiento').val()
                        .replace(/[^0-9.,]/g, '')
                        .replace(/,/g, '');
                    const monto = parseFloat(valorRaw);

                    const concepto = $('#conceptoMovimiento').val().trim();

                    // Validaciones
                    let valido = true;

                    if (isNaN(monto) || monto <= 0) {
                        $('#errorMonto').show();
                        valido = false;
                    } else {
                        $('#errorMonto').hide();
                    }

                    if (!concepto) {
                        $('#errorConcepto').show();
                        valido = false;
                    } else {
                        $('#errorConcepto').hide();
                    }

                    if (!valido) return false;

                    // Deshabilitar botón mientras procesa
                    $('.jconfirm-buttons .btn-success')
                        .prop('disabled', true)
                        .text('Registrando...');

                    registrarMovimiento(tipo, monto, concepto);
                    estadoBoton('#btnRegistroMovimientos', false)
                    return false;
                }
            },
            cancelar: {
                text: 'Cancelar',
                btnClass: 'btn-outline-secondary',
                action: function ()
                {
                    estadoBoton('#btnRegistroMovimientos', false)
                }
            }
        },
        onClose: function () {
                estadoBoton('#btnRegistroMovimientos', false)
            }
    });
}

// ─── AJAX REGISTRAR ───────────────────────────────────────────────────────────
function registrarMovimiento(tipo, monto, concepto) {
    $.ajax({
        url: 'Ventas/RegistrarMovimiento',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify (
            {
                tipo,
                monto,
                concepto
            }
        ),
        success: function (res) {
            if (res.success) {
                const fmt = (val) => new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(val);
                const esEntrada = res.data.tipo === 'Entrada';

                $('.jconfirm').remove();
                $('body').removeClass('jconfirm-noscroll');

                $.alert({
                    title: false,
                    type: esEntrada ? 'green' : 'orange',
                    typeAnimated: true,
                    content: `
                        <div class="text-center py-2">
                            <div style="font-size:2.5rem;">${esEntrada ? '✅' : '✅'}</div>
                            <h5 class="fw-bold mt-2">
                                ${esEntrada ? 'Entrada Registrada' : 'Salida Registrada'}
                            </h5>
                            <p class="text-muted mb-1">${concepto}</p>
                            <span class="badge ${esEntrada ? 'bg-success' : 'bg-danger'} fs-6 px-3 py-2">
                                ${esEntrada ? '➕' : '➖'} ${fmt(monto)}
                            </span>
                        </div>
                    `,
                    buttons: {
                        ok: {
                            text: 'Aceptar',
                            btnClass: esEntrada ? 'btn-success' : 'btn-warning'
                        }
                    }
                });
                
            } else {
                $.alert({
                    title: 'Error',
                    content: res.mensaje,
                    type: 'red'
                });
                $('.jconfirm-buttons .btn-success')
                    .prop('disabled', false)
                    .text('💾 Registrar');
            }
        },
        error: function () {
            $.alert({
                title: 'Error',
                content: 'Error de conexión. Intenta nuevamente.',
                type: 'red'
            });
            $('.jconfirm-buttons .btn-success')
                .prop('disabled', false)
                .text('💾 Registrar');
        }
    });
}