$(document).ready(function () {

    $("input").attr("autocomplete", "off");

    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato).mask(el);
    });

    const longitudDeseada = 12; // Cambia este número para ajustar la longitud de la contraseña
    const contraseñaAleatoria = generarContraseña(longitudDeseada);

    $('.i-checks').iCheck({
        checkboxClass: 'icheckbox_square-green',
        radioClass: 'iradio_square-green',
    });

})

var Roles = new TomSelect('#RolId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona una opción...',
    create: true,
    createFilter: function (input) {
        // Solo muestra "Agregar" cuando no hay resultados visibles
        var resultados = Object.values(this.options).filter(opt =>
            opt.text.toLowerCase().includes(input.toLowerCase())
        );
        return resultados.length === 0;
    },
    onItemAdd: function () {
        this.setTextboxValue('');
        this.control_input.readOnly = true;  // 👈 solo bloquea la escritura
        this.control_input.style.caretColor = 'transparent'; // 👈 oculta el cursor
    },
    onItemRemove: function () {
        this.control_input.readOnly = false; // 👈 reactiva al quitar el item
        this.control_input.style.caretColor = ''; // 👈 restaura el cursor
    },
    onOptionAdd: function (value, item) {
        CrearRol(value);
    },
    render: {
        option: function (data, escape) {
            return `<div class="option d-flex align-items-center gap-2">
                    <i class="ti ti-chevron-right text-primary" style="font-size: 12px;"></i>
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
                     style="width: 22px; height: 22px; min-width: 22px;">
                    <i class="ti ti-circle-plus text-success" style="font-size: 12px;"></i>
                </div>
                <span class="text-muted fw-bold">Agregar:</span>
                <span class="fw-semibold text-success">${escape(data.input)}</span>
            </div>`;
        }
    }
});


$(document).on("click", "#btnGuardar_usuarios", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();

    window['btnGuardar_usuarios'].start();
    Guardarusuarios()
        .then(() => {
            window['btnGuardar_usuarios'].stop();
        })
        .catch((error) => {
            window['btnGuardar_usuarios'].stop();
        });
})

$(document).on("click", "#btnCancelar_usuarios", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();
    vistaUsuarios.close();
})

async function Guardarusuarios() {   
        
    //ESTO SIRVE PARA VALIDAR LOS CAMPOS OBLIGATORIOS
    $.validator.unobtrusive.parse($('#FormMantenimiento-Usuarios'));

    //ESTO SIRVE EN COJUNTO CON $.validator.unobtrusive.parse PARA VALIDAR EL FORMULARIO
    var frmVlalidation = $('#FormMantenimiento-Usuarios').valid();

    var url = '/Admin/Usuarios/CrearUsuario/';
    if (frmVlalidation) {
        var form_Entidad = $('#FormMantenimiento-Usuarios');
        const resultado = await new Promise((resolve, reject) => {
            GuardadEntidad(url, form_Entidad, function (resultado) {
                if (resultado.success) {
                    mensajeOk(resultado.mensaje);
                    vistaUsuarios.close();
                    resolve();
                }
                else {
                    MensajeVentanaAdvertencia(resultado.mensaje);
                    reject();
                }
            });
        });
    }
    else {
        MensajeVentanaAdvertencia('Existen algunos que son obligatorios llenar, <br/> <strong> porfavor Verifique! </strong>');
        reject();
    }
}

var vistaRoles;
function CrearRol(nuevoRol) {
    vistaRoles = $.confirm({
        title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
        ...CONFIG_VENTAJQUERYCONFIRM,
        content: function () {
            var self = this;
            return $.ajax({
                url: '/Admin/Roles/Mantenimiento/',
                method: 'GET',
                data: { param: nuevoRol }
            }).done(function (response) {
                $('.jconfirm-buttons').hide();
                self.setContent(response);
            }).fail(function (xhr) {
                let mensaje = "Ocurrió un error inesperado.";
                try {
                    const json = JSON.parse(xhr.responseText);
                    if (json.mensaje) {
                        mensaje = json.mensaje;
                    }
                } catch (e) { }
                self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>${mensaje}
                        </div>`);
            });
        },
        onClose: function () {

            Roles.clearOptions();
            Roles.clear();
            Roles.removeOption(nuevoRol);

            cargarRoles(function (result) {

                
                //VOLVEMOS A CAGAR LOS REGISTRO
                Roles.addOption(result);

                //FILTRAMOS PARA OBTENER EL ID DEL NUEVO REGISTRO
                const nuevoRolId = result.filter(id => id.text.includes(nuevoRol));

                //Y PONEMOS AL NUEVO REGISTRO EN EL SELECT
                if (nuevoRolId.length > 0) {
                    Roles.setValue(nuevoRolId[0].value);
                }
            });

        },
        buttons: {},
    });

};

function cargarRoles(callback) {
    $.ajax({
        type: 'GET',
        url: '/Admin/Usuarios/TodosRoles',
        cache: false,
        success: function (data) {
            callback(data.data);
        },
        error: function (xhr, resp, text) {
            console.log(xhr, resp, text);
        }
    });
};

$('#checkVerClave').on('ifChanged', function (event) {

    const passwordField = $("#Password");
    const type = passwordField.attr("type") === "password" ? "text" : "password";
    passwordField.attr("type", type);

    const ConfirmpasswordField = $("#ConfirmarPassword");
    const Confirmtype = ConfirmpasswordField.attr("type") === "password" ? "text" : "password";
    ConfirmpasswordField.attr("type", Confirmtype);
});

$('#btnGenClave').on('click', function (event) {

    $("#Password").val('');
    $("#ConfirmarPassword").val('');

    let newClave = '*Prueba123456' //generarContraseña(10);

    $("#Password").val(newClave);
    $("#ConfirmarPassword").val(newClave);
});

function generarContraseña(longitud) {
    const caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()";
    let contraseña = "";
    for (let i = 0; i < longitud; i++) {
        contraseña += caracteres.charAt(Math.floor(Math.random() * caracteres.length));
    }
    return contraseña;
}



function actualizarBadges() {
    const sucursales = $('.chkSucursal:checked').length;
    const permisos = $('.chkPermiso:checked').length;
    $('#badgeSucursales').text(sucursales);
    $('#badgePermisos').text(permisos);
}

$(document).on('change', '.chkSucursal, .chkPermiso', function () {
    actualizarBadges();

    // Resaltar card al marcar
    const card = $(this).closest('.form-check');
    if ($(this).is(':checked')) {
        card.addClass('border-primary bg-primary-subtle');
    } else {
        card.removeClass('border-primary bg-primary-subtle')
            .removeClass((i, c) => (c.match(/border-\w+|bg-\w+-subtle/g) || []).join(' '));
    }
});

// Inicializar badges
actualizarBadges();

$(document).on('input', '#buscadorSucursales', function () {
    filtrarTabla('.fila-sucursal', $(this).val(), '#sinResultadosSucursales');
});

$(document).on('input', '#buscadorPermisos', function () {
    filtrarTabla('.fila-permiso', $(this).val(), '#sinResultadosPermisos');
});

function filtrarTabla(selectorFilas, termino, selectorSinResultados) {
    termino = termino.toLowerCase().trim();
    let visibles = 0;

    $(selectorFilas).each(function () {
        const nombre = $(this).data('nombre') || '';
        const coincide = !termino || nombre.includes(termino);
        $(this).toggle(coincide);
        if (coincide) visibles++;
    });

    $(selectorSinResultados).toggle(visibles === 0);
}