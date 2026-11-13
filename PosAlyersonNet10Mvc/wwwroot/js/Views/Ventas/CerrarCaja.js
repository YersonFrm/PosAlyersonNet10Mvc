// ═══════════════════════════════════════════════════════════════════════════
// CIERRE DE CAJA — flujo compartido (resumen → conteo → cierre → resultado)
//
//   · Caja propia  (Ventas / menú del vendedor):   abrirCierreCaja()
//   · Caja ajena   (Cajas, permiso cerrar_caja_ajena):
//         abrirCierreCaja({ cajaId, onFinalizado, urlResumen, urlCerrar })
//
// Depende de: cerrarSesion() (sesion-ui.js), Inputmask, jquery-confirm.
// ═══════════════════════════════════════════════════════════════════════════

var _cierreCtx = null;

/**
 * Punto de entrada del flujo de cierre de caja.
 * @param {object}   [opciones]
 * @param {string}   [opciones.cajaId]       - Caja a cerrar. Si se omite, cierra la caja del usuario en sesión.
 * @param {function} [opciones.onFinalizado] - Se ejecuta al terminar un cierre de caja AJENA (ej: recargar el DataTable).
 * @param {string}   [opciones.urlResumen]   - Endpoint GET del resumen.
 * @param {string}   [opciones.urlCerrar]    - Endpoint POST del cierre.
 */
function abrirCierreCaja(opciones = {}) {
    _cierreCtx = {
        cajaId:       opciones.cajaId || null,
        esAjena:      !!opciones.cajaId,
        onFinalizado: opciones.onFinalizado || null,
        urlResumen:   opciones.urlResumen || 'Ventas/ObtenerResumen',
        urlCerrar:    opciones.urlCerrar  || 'Ventas/CerrarCaja',
        motivo:       '',
        modalActual:  null
    };

    obtenerResumen();
}

// Botón del menú del vendedor (delegado: funciona aunque el botón se renderice después)
$(document).on('click', '#btnCerrarCaja', function () {
    abrirCierreCaja();
});


// ─── Estado visual del botón del menú (solo aplica a la caja propia) ──────────
function estadoBotonCerrar(cerrando, boton, texto = 'Cerrar caja') {
    const $btn = $('#btnCerrarCaja');

    if (cerrando) {
        $btn.prop('disabled', true).find('.menu-text').text('Cerrando..');
        $btn.find('.menu-icon').html('<span class="spinner-border spinner-border-sm"></span>');
    } else {
        $btn.prop('disabled', false).find('.menu-text').text(texto);
        $btn.find('.menu-icon').html('<span class="menu-icon"><i class="ti ti-stack-front"></i></span>');
    }
}

function rehabilitarBotonesCierre() {
    $('.jconfirm-buttons .btn-danger').prop('disabled', false).text('🔒 Cerrar Caja');
    $('.jconfirm-buttons .btn-warning').prop('disabled', false).text('⚠️ Sí, cerrar con faltante');
}

// ─── PASO 1: Obtener resumen ──────────────────────────────────────────────────
function obtenerResumen() {
    const ctx = _cierreCtx;

    if (!ctx.esAjena) estadoBoton('#btnCerrarCaja', true, { textoCargando: 'Cerrando..' })

    $.ajax({
        url: ctx.urlResumen,
        method: 'GET',
        dataType: 'json',
        data: ctx.cajaId ? { cajaId: ctx.cajaId } : {},
        success: function (res) {
            if (!res.success) {
                $.alert({ title: 'Error', content: res.mensaje, type: 'red' });
                if (!ctx.esAjena) estadoBoton('#btnCerrarCaja', false, { textoFinal: 'Volver a cerrar' })
                return;
            }
            mostrarModalCierre(res.data);
        },
        error: function () {
            $.alert({ title: 'Error', content: 'Error de conexión.', type: 'red' });
            if (!ctx.esAjena) estadoBoton('#btnCerrarCaja', false, { textoCargando: 'Cerrando..' })
        }
    });
}

// ─── PASO 2: Modal con resumen + input ────────────────────────────────────────
function mostrarModalCierre(data) {
    const ctx = _cierreCtx;
    const fmt = (val) => new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(val ?? 0);

    // Filas de métodos de pago — solo mostrar los que tienen valor
    let filasPago = '';
    if (data.totalEfectivo > 0) filasPago += filaResumen('💵 Efectivo', fmt(data.totalEfectivo), 'success');
    if (data.totalTarjeta > 0) filasPago += filaResumen('💳 Tarjeta', fmt(data.totalTarjeta), 'primary');
    if (data.totalTransferencia > 0) filasPago += filaResumen('🏦 Transferencia', fmt(data.totalTransferencia), 'info');
    if (data.totalCredito > 0) filasPago += filaResumen('📋 Crédito', fmt(data.totalCredito), 'warning');
    if (data.totalMixto > 0) filasPago += filaResumen('🔀 Mixto', fmt(data.totalMixto), 'secondary');

    // ← Solo cuando se cierra la caja de otro usuario
    const bannerAjena = ctx.esAjena ? `
        <div class="alert alert-warning py-2 mb-3 fw-semibold">
            <i class="ti ti-alert-triangle me-1"></i>
            Estás cerrando la caja de otro usuario.
        </div>` : '';

    const bloqueMotivo = ctx.esAjena ? `
        <div class="mt-3">
            <small class="text-muted d-block fw-semibold text-uppercase mb-1" style="font-size:0.7rem; letter-spacing:0.5px;">
                Motivo del cierre <span class="text-danger">*</span>
            </small>
            <textarea id="motivoCierre" class="form-control" rows="2" maxlength="255"
                      placeholder="Ej: el cajero no cerró al terminar su turno"></textarea>
            <div id="errorMotivo" class="text-danger mt-1" style="display:none;">
                El motivo es obligatorio.
            </div>
        </div>` : '';

    ctx.modalActual = $.confirm({
        title: false,
        closeIcon: false,
        backgroundDismiss: false,
        typeAnimated: true,
        columnClass: 'col-md-5 col-md-offset-3',
        content: `<div class="py-1">
                    ${bannerAjena}
                    <!-- Encabezado -->
                    <div class="mb-3">
                        <div class="d-flex align-items-center gap-2 mb-3">
                            <div style="font-size:1.75rem;">🏧</div>
                            <h5 class="fw-bold mb-0">Resumen del Turno</h5>
                        </div>
                        <div class="row g-2">
                            <div class="col-12 col-sm-4">
                                <div class="border rounded-3 p-2 text-center h-100">
                                    <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">Caja</small>
                                    <span class="fw-semibold">${data.nombreCaja}</span>
                                </div>
                            </div>
                            <div class="col-12 col-sm-4">
                                <div class="border rounded-3 p-2 text-center h-100">
                                    <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">Cajero</small>
                                    <span class="fw-semibold">${data.cajero}</span>
                                </div>
                            </div>
                            <div class="col-12 col-sm-4">
                                <div class="border rounded-3 p-2 text-center h-100">
                                    <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">Apertura</small>
                                    <span class="fw-semibold d-block" style="font-size:0.85rem;">
                                        ${new Date(data.apertura).toLocaleDateString('es-DO')}
                                    </span>
                                    <span class="text-muted d-block" style="font-size:0.75rem;">
                                        ${new Date(data.apertura).toLocaleTimeString('es-DO')}
                                    </span>
                                </div>
                            </div>
                        </div>
                    </div>

                    <hr class="my-2">

                    <!-- Fondo de apertura -->
                    <div class="d-flex justify-content-between align-items-center flex-wrap px-2 mb-2 gap-1">
                        <span class="text-muted">Fondo de apertura</span>
                        <span class="fw-semibold">${fmt(data.fondoApertura)}</span>
                    </div>

                    <!-- Ventas por método -->
                    <div class="mb-2">
                        <p class="text-muted fw-semibold mb-1 px-2">VENTAS POR MÉTODO DE PAGO</p>
                        ${filasPago || '<p class="text-muted text-center">Sin ventas en este turno</p>'}
                    </div>

                    <!-- Movimientos -->
                    <div class="d-flex justify-content-between align-items-center flex-wrap px-2 mb-1 gap-1">
                        <span class="text-muted">➕ Entradas de efectivo</span>
                        <span class="text-success fw-semibold">${fmt(data.totalEntradas)}</span>
                    </div>
                    <div class="d-flex justify-content-between align-items-center flex-wrap px-2 mb-2 gap-1">
                        <span class="text-muted">➖ Salidas de efectivo</span>
                        <span class="text-danger fw-semibold">${fmt(data.totalSalidas)}</span>
                    </div>

                    <hr class="my-2">

                    <div class="row g-2 mb-3">
                        <!-- Total ventas -->
                        <div class="col-12 col-sm-6">
                            <div class="border rounded-3 p-3 text-center h-100">
                                <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">
                                    Total ventas
                                </small>
                                <span class="fw-bold text-success fs-4">${fmt(data.totalVentas)}</span>
                            </div>
                        </div>

                        <!-- Efectivo esperado -->
                        <div class="col-12 col-sm-6">
                            <div class="border rounded-3 p-3 text-center h-100">
                                <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">
                                    Efectivo esperado en caja
                                </small>
                                <span class="fw-bold text-primary fs-4">${fmt(data.efectivoEsperado)}</span>
                            </div>
                        </div>
                    </div>

                    <hr class="my-2">

                    <!-- Input efectivo contado -->
                    <div class="mb-1">
                        <label class="form-label fw-semibold fs-6">
                            💵 Efectivo contado físicamente
                        </label>
                        <div class="input-group input-group-lg">
                            <span class="input-group-text">RD$</span>
                            <input type="text"
                                   id="efectivoContado"
                                   class="form-control"
                                   placeholder="0.00"
                                   data-mask-format="currency" />
                        </div>
                        <div id="errorEfectivo" class="text-danger mt-1" style="display:none;">
                            Ingresa el monto contado.
                        </div>
                    </div>

                    ${bloqueMotivo}
                </div>`,
        onContentReady: function () {
            setTimeout(function () {
                // Aplicar máscara igual que en apertura
                document.querySelectorAll('#efectivoContado[data-mask-format]').forEach(function (el) {
                    var formato = el.getAttribute('data-mask-format');
                    Inputmask(formato).mask(el);
                });
                document.getElementById('efectivoContado').focus();
            }, 300);

            // ← Si el usuario volvió desde "Corregir monto", recuperar el motivo ya escrito
            if (ctx.esAjena && ctx.motivo) $('#motivoCierre').val(ctx.motivo);

            $('#efectivoContado').on('keydown', function (e) {
                if (e.key === 'Enter')
                    $('.jconfirm-buttons .btn-danger').trigger('click');
            });
        },
        buttons: {
            cerrar: {
                text: '🔒 Cerrar Caja',
                btnClass: 'btn-danger',
                action: function () {
                    const valorRaw = $('#efectivoContado').val()
                        .replace(/[^0-9.,]/g, '')
                        .replace(/,/g, '');

                    const efectivo = parseFloat(valorRaw);

                    if (isNaN(efectivo) || efectivo < 0) {
                        $('#errorEfectivo').show();
                        return false;
                    }

                    $('#errorEfectivo').hide();

                    // ← Cierre ajeno: el motivo es obligatorio (el backend lo revalida)
                    if (ctx.esAjena) {
                        const motivo = ($('#motivoCierre').val() || '').trim();
                        if (!motivo) {
                            $('#errorMotivo').show();
                            return false;
                        }
                        $('#errorMotivo').hide();
                        ctx.motivo = motivo;
                    }

                    // ✅ Verificar si hay faltante antes de cerrar
                    const diferencia = efectivo - data.efectivoEsperado;

                    if (diferencia < 0) {
                        // Hay faltante — pedir confirmación
                        $('.jconfirm').remove();
                        $('body').removeClass('jconfirm-noscroll');

                        ctx.modalActual = $.confirm({
                            title: false,
                            closeIcon: false,
                            backgroundDismiss: false,
                            typeAnimated: true,
                            columnClass: 'col-md-4 col-md-offset-4',
                            content: `<div class="text-center py-2">
                                <div style="font-size:3rem;">⚠️</div>
                                <h5 class="fw-bold mt-2 text-warning">Faltante Detectado</h5>
                                <hr class="my-3">
                                <div class="d-flex justify-content-between px-3 mb-2">
                                    <span class="text-muted">Efectivo esperado</span>
                                    <span class="fw-semibold">${fmt(data.efectivoEsperado)}</span>
                                </div>
                                <div class="d-flex justify-content-between px-3 mb-2">
                                    <span class="text-muted">Efectivo contado</span>
                                    <span class="fw-semibold">${fmt(efectivo)}</span>
                                </div>
                                <hr class="my-2">
                                <div class="d-flex justify-content-between px-3 mb-3">
                                    <span class="fw-bold text-danger">Faltante</span>
                                    <span class="fw-bold text-danger fs-6">${fmt(Math.abs(diferencia))}</span>
                                </div>
                                <!-- Observaciones -->
                                <div class="text-start mb-2">
                                    <label class="form-label fw-semibold">Motivo del faltante</label>
                                    <textarea id="observacionesFaltante"
                                              class="form-control"
                                              rows="3"
                                              placeholder="Describe el motivo del faltante..."></textarea>
                                    <div id="errorObservaciones" class="text-danger fs-6 mt-1" style="display:none;">
                                        Ingresa el motivo del faltante.
                                    </div>
                                </div>
                                <div class="alert alert-warning py-2 text-start mb-0 fs-6 fw-semibold">
                                    <i class="bi bi-exclamation-triangle me-1"></i>
                                    Esta acción quedará registrada con el motivo indicado.
                                </div>
                            </div>
                        `,
                            buttons: {
                                confirmar: {
                                    text: '⚠️ Sí, cerrar con faltante',
                                    btnClass: 'btn-warning',
                                    action: function () {
                                        const obs = $('#observacionesFaltante').val().trim();
                                        if (!obs) {
                                            $('#errorObservaciones').show();
                                            return false;
                                        }
                                        cerrarCaja(efectivo, data.efectivoEsperado, obs);
                                        return false;
                                    }
                                },
                                corregir: {
                                    text: '✏️ Corregir monto',
                                    btnClass: 'btn-outline-secondary',
                                    action: function () {
                                        // Volver al modal de cierre
                                        mostrarModalCierre(data);
                                    }
                                }
                            }
                        });

                        return false;
                    }

                    cerrarCaja(efectivo, data.efectivoEsperado);
                    return false;
                }
            },
            cancelar: {
                text: 'Cancelar',
                btnClass: 'btn-outline-danger',
                action: function () {
                    if (!ctx.esAjena) estadoBoton('#btnCerrarCaja', false, { textoCargando: 'Cerrando..' })
                }
            }
        }
    });
}

// ─── PASO 3: Cerrar caja ──────────────────────────────────────────────────────
function cerrarCaja(efectivoContado, efectivoEsperado, observaciones = null) {
    const ctx = _cierreCtx;

    $('.jconfirm-buttons .btn-danger, .jconfirm-buttons .btn-warning')
        .prop('disabled', true)
        .text('Cerrando...');

    $.ajax({
        url: ctx.urlCerrar,
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            cajaId: ctx.cajaId,
            efectivoContado: efectivoContado,
            observaciones: observaciones,
            motivoCierre: ctx.esAjena ? ctx.motivo : null
        }),
        success: function (res) {
            if (res.success) {
                // ← Cierra el modal que quedaba debajo del resultado
                if (ctx.modalActual) ctx.modalActual.close();
                mostrarResultadoCierre(res.data);
            } else {
                $.alert({ title: 'Error', content: res.mensaje, type: 'red' });
                rehabilitarBotonesCierre();
            }
        },
        error: function () {
            $.alert({ title: 'Error', content: 'Error de conexión.', type: 'red' });
            rehabilitarBotonesCierre();
        }
    });
}

// ─── PASO 4: Resultado del cierre ─────────────────────────────────────────────
function mostrarResultadoCierre(res) {
    const ctx = _cierreCtx;
    const fmt = (val) => new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(val ?? 0);
    const diferencia = res.diferencia;
    const esSobrante = diferencia > 0;
    const esFaltante = diferencia < 0;

    const colorDif = esSobrante ? 'success' : esFaltante ? 'danger' : 'secondary';
    const iconoDif = esSobrante ? '📈' : esFaltante ? '📉' : '✅';
    const textoDif = esSobrante ? 'Sobrante' : esFaltante ? 'Faltante' : 'Sin diferencia';

    const avisoFaltante = ctx.esAjena
        ? 'El faltante quedó registrado en el corte de esta caja.'
        : 'Hay un faltante en caja. Reporta al administrador.';

    $.confirm({
        title: false,
        closeIcon: false,
        backgroundDismiss: false,
        typeAnimated: true,
        columnClass: 'col-md-4 col-md-offset-4',
        content: `
            <div class="text-center py-2">
                <div style="font-size:3.5rem;">${esFaltante ? '⚠️' : '✅'}</div>
                <h5 class="fw-bold mt-2 mb-1 text-${esFaltante ? 'warning' : 'success'}">
                    Caja Cerrada
                </h5>
                <hr class="my-3">
                <div class="d-flex justify-content-between px-3 mb-2">
                    <span class="text-muted">Efectivo esperado</span>
                    <span class="fw-semibold">${fmt(res.efectivoEsperado)}</span>
                </div>
                <div class="d-flex justify-content-between px-3 mb-2">
                    <span class="text-muted">Efectivo contado</span>
                    <span class="fw-semibold">${fmt(res.efectivoContado)}</span>
                </div>
                <hr class="my-2">
                <div class="d-flex justify-content-between px-3 mb-3">
                    <span class="fw-bold">${iconoDif} ${textoDif}</span>
                    <span class="fw-bold text-${colorDif} fs-6">
                        ${fmt(Math.abs(diferencia))}
                    </span>
                </div>
                ${esFaltante ? `
                <div class="alert alert-warning fs-6 py-2 mb-0 text-start fw-semibold">
                    <i class="bi bi-exclamation-triangle me-1"></i>
                    ${avisoFaltante}
                </div>` : ''}
            </div>
        `,
        buttons: {
            finalizar: {
                text: ctx.esAjena ? '✅ Aceptar' : '✅ Finalizar Turno',
                btnClass: `btn-${esFaltante ? 'warning' : 'success'} w-100`,
                action: function () {
                    if (ctx.esAjena) {
                        // ← NO cerrar sesión: quien cierra es otro usuario, su turno sigue
                        if (typeof ctx.onFinalizado === 'function') ctx.onFinalizado();
                    } else {
                        cerrarSesion();
                    }
                }
            }
        }
    });
}

// ─── Helper: fila de resumen ──────────────────────────────────────────────────
function filaResumen(label, valor, color) {
    return `
        <div class="d-flex justify-content-between align-items-center px-2 mb-1">
            <span>${label}</span>
            <span class="badge bg-${color} fs-6">${valor}</span>
        </div>
    `;
}