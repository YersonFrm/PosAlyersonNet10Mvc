var mostrarSucursales = document.getElementById('mostrarSucursalesInput').value === 'true';
var opcionesUsuarios = document.getElementById('opcionesUsuariosJson')
    ? JSON.parse(document.getElementById('opcionesUsuariosJson').value)
    : [];
var Usuarios = null;
var SucursalesSelect = null;


$(document).ready(function () {
    $("input").attr("autocomplete", "off");

    // ← Solo inicializar si el elemento existe
    if (document.getElementById('UsuarioId')) {
        inicializarUsuarioSelect();
    }

    // ← Verificar que el elemento exista antes de inicializar
    if (mostrarSucursales && document.getElementById('selectSucursales')) {
        inicializarSucursalesSelect();
    }
});

function inicializarUsuarioSelect() {
    Usuarios = new TomSelect('#UsuarioId', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona una opción...',
        dropdownParent: 'body',
        create: true,
        createFilter: function (input) {
            var resultados = Object.values(this.options).filter(opt =>
                opt.text.toLowerCase().includes(input.toLowerCase())
            );
            return resultados.length === 0;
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
        onOptionAdd: function (value, item) {
            CrearUsuarios(value);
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

function inicializarSucursalesSelect() {
    const el = document.getElementById('selectSucursales');
    if (!el) return; // ← salir si no existe
    SucursalesSelect = new TomSelect('#selectSucursales', {
        plugins: ['remove_button'],
        placeholder: 'Selecciona sucursales...',
        dropdownParent: 'body',
        create: false,
        onItemAdd: function () {
            this.setTextboxValue('');
        },
        onChange: function (valores) {
            renderizarCajasPorSucursal(valores);
        },
        render: {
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
}

// ── Renderizar bloque por sucursal ────────────────────────────────────────────
function renderizarCajasPorSucursal(sucursalIds) {
    const $contenedor = $('#contenedorCajas').empty();
    if (!sucursalIds || sucursalIds.length === 0) return;

    const optionsHtml = opcionesUsuarios.map(u =>
        `<option value="${u.value}">${u.text}</option>`
    ).join('');

    sucursalIds.forEach((sucursalId, index) => {
        const nombreSucursal = SucursalesSelect.options[sucursalId]?.text ?? sucursalId;
        const selectId = `usuarioCaja_${index}`;

        $contenedor.append(`
            <div class="card border mb-2">
                <div class="card-header py-2 px-3 bg-primary-subtle">
                    <i class="ti ti-building me-1 text-primary"></i>
                    <span class="fw-semibold text-primary">${nombreSucursal}</span>
                </div>
                <div class="card-body py-2 px-3">
                    <div class="row g-2">
                        <div class="col-md-6">
                            <label class="form-label small fw-semibold">Nombre de la caja</label>
                            <input type="text"
                                   class="form-control form-control-sm"
                                   name="Cajas[${index}].Nombre"
                                   placeholder="Ej: Caja Principal"
                                   autocapitalize="off" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label small fw-semibold">Usuario asignado</label>
                            <select class="form-select form-select-sm"
                                    id="${selectId}"
                                    name="Cajas[${index}].UsuarioId">
                                <option value="">-- Sin usuario --</option>
                                ${optionsHtml}
                            </select>
                        </div>
                        <input type="hidden" name="Cajas[${index}].SucursalId" value="${sucursalId}" />
                        <input type="hidden" name="Cajas[${index}].Estado" value="${2}" />
                    </div>
                </div>
            </div>`);

        // ← Aplicar TomSelect al select recién creado
        new TomSelect(`#${selectId}`, {
            plugins: ['clear_button'],
            placeholder: 'Selecciona un usuario...',
            dropdownParent: 'body',
            create: false,
            render: {
                option: function (data, escape) {
                    return `<div class="option d-flex align-items-center gap-2">
                                <i class="ti ti-user text-primary" style="font-size:12px;"></i>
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


    });

}// ── Guardar ───────────────────────────────────────────────────────────────────

$(document).on('click', '#btnGuardar_cajas', async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    if (mostrarSucursales && SucursalesSelect) { // ← verificar que exista

        const sucursalIds = SucursalesSelect.getValue();

        if (!sucursalIds.length) {
            MensajeVentanaAdvertencia('Selecciona al menos una sucursal.');
            return;
        }

        let valido = true;
        const cajas = [];

        sucursalIds.forEach((sucursalId, index) => {
            const $input = $(`input[name="Cajas[${index}].Nombre"]`);
            const nombre    = $input.val()?.trim();
            
            if (!nombre) {
                $input.addClass('is-invalid');
                valido = false;

            } else {
                $input.removeClass('is-invalid');
                cajas.push({
                    sucursalId,
                    nombre
                });
            }
        });

        if (!valido) {
            MensajeVentanaAdvertencia('Todos los nombres de caja son obligatorios.');
            return;
        }

        $('#cajasJson').val(JSON.stringify(cajas));
    }

    btnGuardar_cajas.start();
    Guardar()
        .then(() => { })
        .catch(() => {
            btnGuardar_cajas.stop();
        });
});

$(document).on('click', '#btnCancelar_cajas', function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaCajas.close();
});

async function Guardar()
{
    $.validator.unobtrusive.parse($('#FormMantenimiento-Cajas'));
    var frmValidation = $('#FormMantenimiento-Cajas').valid();
    var url           = '/Cajas/Mantenimiento/';

    if (frmValidation)
    {
        var form_Entidad = $('#FormMantenimiento-Cajas');
        const resultado  = await new Promise((resolve, reject) => {
            GuardadEntidad(url, form_Entidad, function (resultado) {
                if (resultado.success) {
                    mensajeOk(resultado.mensaje);
                    vistaCajas.close();
                    resolve();
                } else {
                    MensajeVentanaAdvertencia(resultado.mensaje);
                    reject();
                }
            });
        });
    } else {
        MensajeVentanaAdvertencia('Existen algunos campos obligatorios, <br/> <strong>por favor verifique!</strong>');
        throw new Error('Validación fallida');
    }
}

// ── Crear usuario desde el selector ──────────────────────────────────────────
var vistaUsuarios;
function CrearUsuarios(nuevoUsuario) {

    if (!Usuarios) return; // ← seguridad

    vistaUsuarios = $.confirm({
        title: '',
        ...CONFIG_VENTAJQUERYCONFIRM,
        content: function () {
            var self = this;
            return $.ajax({
                url: '/Admin/Usuarios/CrearUsuario/',
                method: 'GET',
                data: { param: nuevoUsuario }
            }).done(function (response) {
                $('.jconfirm-buttons').hide();
                self.setContent(response);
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
            });
        },
        onClose: function () {
            Usuarios.clearOptions();
            Usuarios.clear();
            Usuarios.removeOption(nuevoUsuario);

            cargarUsuarios(function (result) {
                Usuarios.addOption(result);
                const nuevoUsuarioId = result.filter(id => id.text.includes(nuevoUsuario));
                if (nuevoUsuarioId.length > 0)
                    Usuarios.setValue(nuevoUsuarioId[0].value);
            });
        },
        buttons: {}
    });
}

function cargarUsuarios(callback) {
    $.ajax({
        type: 'GET',
        url:  '/Cajas/TodosUsuarios',
        cache: false,
        success: function (data) {
            callback(data.data);
        },
        error: function (xhr, resp, text) {
            console.log(xhr, resp, text);
        }
    });
}