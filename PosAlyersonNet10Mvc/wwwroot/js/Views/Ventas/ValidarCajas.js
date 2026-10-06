// ─── Agregar en NuevaVenta.cshtml dentro de @section Scripts ─────────────────
// Llamar al cargar la página para verificar si la caja está abierta

$(document).ready(function () {
    verificarCaja();
});

// ✅ Equivalente con $.ajax explícito
function verificarCaja() {
    $.ajax({
        url: 'Ventas/VerificarEstadoCaja',
        method: 'GET',
        dataType: 'json',
        success: function (datos) {
            var data = datos.data; // Asignar el objeto recibido a la variable data
            if (data.estado === 'sin_caja') {
                $.confirm({
                    title: false,
                    closeIcon: false,
                    backgroundDismiss: false,
                    typeAnimated: true,
                    columnClass: 'col-md-4 col-md-offset-4',
                    content: `<div class="text-center py-2">
                                <div style="font-size:4rem; line-height:1;">🔒</div>
                                <h4 class="mt-3 mb-1 fw-bold text-danger">USUARIO SIN CAJA ASIGNADA</h4>
                                <p class="text-muted mb-0">
                                    Tu usuario no tiene ninguna caja registradora asignada.
                                </p>
                                <hr class="my-3">
                                <div class="alert alert-warning py-2 mb-0 text-center">
                                    <i class="bi bi-info-circle me-1"></i>
                                    Comunícate con el administrador del sistema para que te asigne una caja antes de continuar.
                                </div>
                            </div>`,
                    buttons: {
                        cerrarSesion: {
                            text: 'INICIO',
                            btnClass: 'btn-success w-100',
                            action: function () {
                                window.location.href = '/Home/Index'
                            }
                        }
                    }
                });
                return;
            }

            if (data.estado === 'suspendida') {
                $.confirm({
                    title: false,
                    closeIcon: false,
                    backgroundDismiss: false,
                    typeAnimated: true,
                    columnClass: 'col-md-4 col-md-offset-4',
                    content: `<div class="text-center py-2">
                                <div style="font-size:4rem; line-height:1;">⚠️</div>
                                <h4 class="mt-3 mb-1 fw-bold text-warning">CAJA SUSPENDIDA</h4>
                                <p class="text-muted mb-0">
                                    Tu caja registradora ha sido suspendida temporalmente.
                                </p>
                                <hr class="my-3">
                                <div class="d-flex align-items-center justify-content-center gap-2 mb-3">
                                    <i class="bi bi-cash-register fs-5 text-secondary"></i>
                                    <span class="badge bg-secondary fs-6 px-3 py-2">${data.nombreCaja}</span>
                                </div>
                                <div class="alert alert-warning py-2 mb-0 text-center">
                                    <i class="bi bi-info-circle me-1"></i>
                                    Comunícate con el administrador para reactivar tu caja.
                                </div>
                            </div>`,
                    buttons: {
                        cerrarSesion: {
                            text: 'Cerrar Sesión',
                            btnClass: 'btn-warning w-100',
                            action: function () {
                                cerrarSesion();
                            }
                        }
                    }
                });
                return;
            }

            if (data.estado === 'cerrada') {
                mostrarModalApertura(data.cajaId, data.nombreCaja);
                return;
            }

            // abierta → todo bien

        },
        error: function () {
            $.alert({
                title: 'Error',
                content: 'No se pudo verificar el estado de la caja.',
                type: 'red'
            });
        }
    });
}

function mostrarModalApertura(cajaId, nombreCaja) {
    var hoy = new Date();

    // Obtener día, mes y año
    var dia = hoy.getDate().toString().padStart(2, '0');     // dd
    var mes = (hoy.getMonth() + 1).toString().padStart(2, '0'); // mm
    var anio = hoy.getFullYear();                           // yyyy

    // Formato dd/mm/yyyy
    var fechaCompleta = dia + "/" + mes + "/" + anio;

    $.confirm({
        title: ``,
        columnClass: 'col-md-5 col-md-offset-3',
        closeIcon: false,       // no se puede cerrar sin abrir
        backgroundDismiss: false,    // no se cierra al hacer clic fuera
        type: 'blue',
        typeAnimated: true,
        content: `
                <div class="d-flex align-items-start gap-2 mb-1">
                    <div style="font-size:1.75rem; line-height:1;">🔓</div>
                    <div>
                        <h5 class="fw-bold mb-0">Apertura de Caja - ${fechaCompleta}</h5>
                        <span class="text-muted fs-8">Para comenzar a operar debes abrir tu caja</span>
                    </div>
                </div>

                <hr class="my-3">

                <div class="border rounded-3 p-2 text-center mb-3">
                    <small class="text-muted d-block fw-semibold text-uppercase" style="font-size:0.7rem; letter-spacing:0.5px;">
                        Caja
                    </small>
                    <span class="fw-semibold">${nombreCaja}</span>
                </div>

                <div class="mb-2">
                    <small class="text-muted d-block fw-semibold text-uppercase mb-1" style="font-size:0.7rem; letter-spacing:0.5px;">
                        Fondo inicial en efectivo
                    </small>
                    <div class="input-group input-group-lg">
                        <span class="input-group-text">RD$</span>
                        <input type="text"
                               id="fondoApertura"
                               class="form-control text-start"
                               placeholder="0.00"
                               data-mask-format="currency"
                               data-toggle="input-mask" />
                    </div>
                    <div id="errorFondo" class="text-danger mt-1" style="display:none;">
                        El fondo debe ser mayor a cero.
                    </div>
                </div>
            `,
        onContentReady: function () {
            setTimeout(function () {
                // Replicar exactamente lo que hace tu document.ready
                document.querySelectorAll('#fondoApertura[data-mask-format]').forEach(function (el) {
                    var formato = el.getAttribute('data-mask-format');
                    Inputmask(formato).mask(el);
                });
                document.getElementById('fondoApertura').focus();
            }, 300);

            $('#fondoApertura').on('keydown', function (e) {
                if (e.key === 'Enter') {
                    $('.jconfirm-buttons .btn-blue').trigger('click');
                }
            });
        },
        buttons: {
            cerrar: {
                text: '↩️ Salir',
                btnClass: 'btn-red',
                action: function () {
                    cerrarSesion();
                    return false;
                }
            },

            abrir: {
                text: '✅ Abrir Caja',
                btnClass: 'btn-blue',
                action: function () {
                    const valorRaw = $('#fondoApertura').val()
                        .replace(/[^0-9.,]/g, '')  // quita todo excepto números, punto y coma
                        .replace(/,/g, '')          // quita las comas de miles → "8500.00"
                        .trim();

                    const fondo = parseFloat(valorRaw);

                    if (!fondo || isNaN(fondo) || fondo <= 0) {
                        $('#errorFondo').show();
                        return false;
                    }

                    $('#errorFondo').hide();
                    abrirCaja(fondo, cajaId);
                    return false;
                }
            }

        }
    });
}

function abrirCaja(fondo, cajaId) {
    // Deshabilitar el botón mientras procesa
    $('.jconfirm-buttons .btn-blue')
        .prop('disabled', true)
        .text('Abriendo...');

    $.ajax({
        url: 'Ventas/AbrirCaja',
        method: 'POST',        
        data:
        {
            CajaId: cajaId,
            FondoApertura: fondo
        },
        success: function (data) {
            if (data.success) {

                mensajeOk(data.mensaje);

                setTimeout(function () {
                    location.reload();
                }, 3000);

                //$.confirm({
                //    title: '✅ Caja Abierta',
                //    content: data.mensaje,
                //    type: 'green',
                //    buttons: {
                //        ok: {
                //            text: 'Comenzar',
                //            btnClass: 'btn-green',
                //            action: function () {
                //                location.reload(); // recargar para activar Alpine.js
                //            }
                //        }
                //    }
                //});

            }
            else
            {
                $('.jconfirm-buttons .btn-blue')
                    .prop('disabled', false)
                    .text('✅ Abrir Caja');

                $.alert({
                    title: 'Error',
                    content: data.mensaje,
                    type: 'red'
                });
            }
        },
        error: function () {
            $('.jconfirm-buttons .btn-blue')
                .prop('disabled', false)
                .text('✅ Abrir Caja');

            $.alert({
                title: 'Error',
                content: 'Error de conexión. Intenta nuevamente.',
                type: 'red'
            });
        }
    });
}

