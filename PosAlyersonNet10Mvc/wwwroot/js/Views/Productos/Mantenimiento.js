
// ══════════════════════════════════════════════════════════════════════════
// TOM SELECT — Categorías, Proveedores, Unidad de Medida
// ══════════════════════════════════════════════════════════════════════════
var Proveedores = new TomSelect('#ProveedorId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona una opción...',
    dropdownParent: 'body',
    create: true,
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
        CrearProveedor(value);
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

var Categorias = new TomSelect('#CategoriaId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona una opción...',
    dropdownParent: 'body',
    create: true,
    preload: 'focus',            // carga la lista una vez, al abrir el select
    shouldLoad: () => false,     // sin petición por tecla: se filtra en memoria

    optgroupField: 'group',        // ← el campo del JSON donde viene el padre
    lockOptgroupOrder: true,       // ← respeta el orden en que llegan los grupos

    load: function (query, callback) {
        const ts = this;  
        $.ajax({
            type: 'GET',
            url: '/Catalogos/GetAllCategorias',   // el mismo endpoint de hoy
            cache: false,
            success: (res) => {
                const items = res.data ?? [];

                // 1) registrar los grupos (padres) antes de entregar las opciones
                [...new Set(items.map(i => i.group).filter(Boolean))]
                    .forEach(g => ts.addOptionGroup(g, { label: g }));

                // 2) la opción ya sembrada por el servidor (la seleccionada) no trae grupo:
                //    TomSelect ignora duplicados, así que hay que actualizarla
                items.forEach(i => { if (ts.options[i.value]) ts.updateOption(i.value, i); });

                callback(items);
            },
            error: () => callback()             // siempre responder, o el spinner queda pegado
        });
    },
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
        CrearCategoria(value);
    },
    render: {
        optgroup_header: function (data, escape) {
            return `<div class="optgroup-header d-flex align-items-center gap-2 px-2 py-1
                                bg-primary-subtle text-primary fw-semibold">
                        <i class="ti ti-folder" style="font-size:12px;"></i>
                        ${escape(data.label)}
                    </div>`;
        },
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

var UnidadMedidaSelect; // ← se inicializa en el $(document).ready

// ══════════════════════════════════════════════════════════════════════════
// INICIALIZACIÓN — un solo $(document).ready consolidado
// ══════════════════════════════════════════════════════════════════════════
$(document).ready(function () {
    $("input").attr("autocomplete", "off");
    $("input.form-control").css("text-align", "left");

    UnidadMedidaSelect = new TomSelect('#UnidadMedida', {
        plugins: ['clear_button'],
        placeholder: 'Selecciona una opción...',
        persist: false,
        render: {
            no_results: function () {
                return '<div class="no-results">No se encontraron resultados</div>';
            },
            loading: function () {
                return '<div class="loading">Buscando...</div>';
            }
        }
    });

    document.querySelectorAll('[data-mask-format]').forEach(function (el) {
        var formato = el.getAttribute('data-mask-format');
        Inputmask(formato, { rightAlign: false }).mask(el);
    });

    actualizarBadgeSucursales();

    // ← Al cargar en modo edición, calcular precio sin ITBIS si ya hay un valor
    const precioVenta = parsearMoneda($('#PrecioVenta').val());
    if (precioVenta > 0) {
        calcularPrecios('conItbis');
    }
});

// ══════════════════════════════════════════════════════════════════════════
// GUARDAR / CANCELAR
// ══════════════════════════════════════════════════════════════════════════
$(document).on("click", "#btnGuardar_productos", async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

    if (!validarFormularioConTabs('#FormMantenimiento-Productos'))
    {
        MensajeVentanaAdvertencia('Existen algunos campos obligatorios, <br/><strong>por favor verifique!</strong>');
        return;
    }
    const archivos = pondImagenes.getFiles();
    const total = $('#imagenesExistentes .imagen-guardada').length + archivos.length;

    if (total > 5) {
        MensajeVentanaAdvertencia('Máximo 5 imágenes por producto.');
        return;
    }

    const extras = {};

    if (total > 0) {
        if (!principalKey) {
            $('#avisoPrincipal').show();
            MensajeVentanaAdvertencia('Elige cuál será la imagen principal.');
            return;
        }

        if (principalKey.startsWith('e:'))
            extras.ImagenPrincipalId = principalKey.substring(2);
        else
            extras.ImagenPrincipalIndice = archivos.findIndex(f => 'n:' + f.id === principalKey);
    }

    btnGuardar_productos.start();
    try {

        const sucursales = [];
        $('input[name$=".SucursalId"]').each(function () {
            const sucursalId = $(this).val();
            if (!sucursalId || sucursalId === '00000000-0000-0000-0000-000000000000') return;

            sucursales.push({
                sucursalId: sucursalId,
                id: $(`input[name="SucursalesProducto[${sucursalId}].Id"]`).val() || '00000000-0000-0000-0000-000000000000',
                stockActual: parseInt($(`input[name="SucursalesProducto[${sucursalId}].StockActual"]`).val()) || 0,
                stockMinimo: parseInt($(`input[name="SucursalesProducto[${sucursalId}].StockMinimo"]`).val()) || 0,
                estado: $(`input[name="SucursalesProducto[${sucursalId}].Estado"]`).is(':checked')
            });
        });

        $('#sucursalesJson').val(JSON.stringify(sucursales));

        await procesarGuardadoConImagenes(
            '#FormMantenimiento-Productos',
            '/Productos/Mantenimiento/',
            vistaProductos,
            archivos.map(f => f.file),
            extras 
        );
    }
    catch (e)
    {
    }
    finally
    {
        btnGuardar_productos.stop();
    }
});

$(document).on("click", "#btnCancelar_productos", function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();
    vistaProductos.close();
});

async function GuardarProductos() {
    // ← Serializar sucursales seleccionadas antes de guardar
    const sucursales = [];
    $('input[name$=".SucursalId"]').each(function () {
        const sucursalId = $(this).val();
        if (!sucursalId || sucursalId === '00000000-0000-0000-0000-000000000000') return;

        sucursales.push({
            sucursalId: sucursalId,
            id: $(`input[name="SucursalesProducto[${sucursalId}].Id"]`).val() || '00000000-0000-0000-0000-000000000000',
            stockActual: parseInt($(`input[name="SucursalesProducto[${sucursalId}].StockActual"]`).val()) || 0,
            stockMinimo: parseInt($(`input[name="SucursalesProducto[${sucursalId}].StockMinimo"]`).val()) || 0,
            estado: $(`input[name="SucursalesProducto[${sucursalId}].Estado"]`).is(':checked')
        });
    });

    $('#sucursalesJson').val(JSON.stringify(sucursales));

    btnGuardar_categorias.start();

    try {
        await procesarGuardado(
            '#FormMantenimiento-Categorias', //ID DEL FORMULARIO
            '/Categorias/Mantenimiento/',    // URL DEL CONTROLADOR
            vistaCategorias                  // OBJETO DE LA VISTA ACTUAL, SE USA PARA CERRARLA DESDE LA FUNCION GuardarEntidad(
        );
        // Si llega aquí, todo salió bien
    } catch (error) {
        // El error ya fue notificado en la función procesarGuardado, 
        // aquí solo detenemos procesos de UI si es necesario.
    } finally {
        btnGuardar_categorias.stop();
    }


    $.validator.unobtrusive.parse($('#FormMantenimiento-Productos'));
    var frmValidation = $('#FormMantenimiento-Productos').valid();

    var url = '/Productos/Mantenimiento/';
    if (frmValidation) {
        var form_Entidad = $('#FormMantenimiento-Productos');
        await new Promise((resolve, reject) => {
            GuardadEntidad(url, form_Entidad, function (resultado) {
                if (resultado.success) {
                    if (resultado?.producto) {
                        $(document).trigger('productoGuardado', [resultado.producto]);
                        $('#buscadorProducto').val('');
                    }
                    mensajeOk(resultado.mensaje);
                    vistaProductos.close();
                    resolve();
                } else {
                    MensajeVentanaAdvertencia(resultado.mensaje);
                    reject();
                }
            });
        });
    } else {
        MensajeVentanaAdvertencia('Existen algunos campos obligatorios, <br/><strong>por favor verifique!</strong>');
        throw new Error('Validación fallida');
    }
}

// ══════════════════════════════════════════════════════════════════════════
// CÓDIGO DE BARRAS
// ══════════════════════════════════════════════════════════════════════════
$(document).on('keypress', '#CodigoBarras', function (e) {
    if (!/^\d$/.test(e.key)) e.preventDefault();
});

$(document).on('paste', '#CodigoBarras', function (e) {
    e.preventDefault();
    const texto = (e.originalEvent.clipboardData || window.clipboardData)
        .getData('text')
        .replace(/\D/g, '')
        .substring(0, 13);
    $(this).val(texto);
});

$(document).on('blur', '#CodigoBarras', function () {
    const codigo = $(this).val().trim();

    if (!codigo) return;

    if (codigo.length !== 13) {
        $(this).addClass('is-invalid');
        $('#btnDescargarCodigo').hide();
        MensajeVentanaAdvertencia("El código debe ser de 13 números.");
        return;
    }

    $(this).removeClass('is-invalid');

    $.get('/Productos/GenerarCodigoBarras', { codigo: codigo }, function (data) {
        if (data.imagen) {
            $('#previewCodigoBarras').attr('src', data.imagen).show();
            $('#sinCodigo').hide();
            $('#linkDescargar').attr({
                href: data.imagen,
                download: `barcode_${data.codigo}`
            });
            $('#btnDescargarCodigo').show();
            $('#CodigoBarras').removeClass('is-invalid');
        } else {
            $('#CodigoBarras').addClass('is-invalid');
            $('#btnDescargarCodigo').hide();
            MensajeVentanaAdvertencia(data.error);
        }
    });
});

// ══════════════════════════════════════════════════════════════════════════
// CREAR PROVEEDOR (desde TomSelect)
// ══════════════════════════════════════════════════════════════════════════
var vistaProveedores;
function CrearProveedor(nuevoProveedor) {
    let error = true;
    vistaProveedores = $.confirm({
        title: '',
        ...CONFIG_VENTAJQUERYCONFIRM,
        content: function () {
            var self = this;
            return $.ajax({
                url: '/Proveedores/Mantenimiento/',
                method: 'GET',
                data: { param: nuevoProveedor }
            }).done(function (response) {
                $('.jconfirm-buttons').hide();
                self.setContent(response);
            }).fail(function (xhr) {
                error = false;
                let mensaje = "Ocurrió un error inesperado.";
                try {
                    json = JSON.parse(xhr.responseText);
                    if (json.mensaje) mensaje = json.mensaje;
                } catch (e) { }
                self.setContent(`
                    <div class="alert alert-danger">
                        <i class="ti ti-alert-circle me-2"></i>${mensaje}
                    </div>`);
            });
        },
        onClose: function () {

            if (!error) return;

            Proveedores.clearOptions();
            Proveedores.clear();
            Proveedores.removeOption(nuevoProveedor);

            cargarProveedores(function (result) {
                Proveedores.addOption(result);
                const nuevoProveedorId = result.filter(id => id.text.includes(nuevoProveedor));
                if (nuevoProveedorId.length > 0) {
                    Proveedores.setValue(nuevoProveedorId[0].value, true); // ← silent
                }
            });
        },
        buttons: {},
    });
}
function cargarProveedores(callback) {
    $.ajax({
        type: 'GET',
        url: '/Productos/TodosProveedores',
        cache: false,
        success: function (data) { callback(data.data); },
        error: function (xhr, resp, text) { console.log(xhr, resp, text); }
    });
}

// ══════════════════════════════════════════════════════════════════════════
// CREAR CATEGORÍA (desde TomSelect — con soporte de optgroup)
// ══════════════════════════════════════════════════════════════════════════
var vistaCategorias;
function CrearCategoria(nuevaCategoria) {
    let error = true;
    vistaCategorias = $.confirm({
        title: '',
        ...CONFIG_VENTAJQUERYCONFIRM,
        content: function () {
            var self = this;
            return $.ajax({
                url: '/Categorias/Mantenimiento/',
                method: 'GET',
                data: { param: nuevaCategoria }
            }).done(function (response) {                
                $('.jconfirm-buttons').hide();
                self.setContent(response);
            }).fail(function (xhr) {
                error = false;
                let mensaje = "Ocurrió un error inesperado.";
                try {
                    json = JSON.parse(xhr.responseText);
                    if (json.mensaje) mensaje = json.mensaje;
                } catch (e) { }
                self.setContent(`
                    <div class="alert alert-danger">
                        <i class="ti ti-alert-circle me-2"></i>${mensaje}
                    </div>`);
            });
        },
        onClose: function () {
            if (!error) return;

            Categorias.clearOptions();
            Categorias.clear();
            Categorias.removeOption(nuevaCategoria);

            cargarCategorias(function (result) {
                const gruposCreados = new Set();

                result.forEach(item => {
                    const nombreGrupo = item.group?.name;

                    if (nombreGrupo && !gruposCreados.has(nombreGrupo)) {
                        Categorias.addOptionGroup(nombreGrupo, { label: nombreGrupo });
                        gruposCreados.add(nombreGrupo);
                    }

                    Categorias.addOption({
                        value: item.value,
                        text: item.text,
                        optgroup: nombreGrupo
                    });
                });

                Categorias.refreshOptions(false);

                const nuevaCategoriaId = result.filter(id => id.text.includes(nuevaCategoria));
                if (nuevaCategoriaId.length > 0) {
                    Categorias.setValue(nuevaCategoriaId[0].value, true); // ← silent
                }
            });
        },
        buttons: {},
    });
}
function cargarCategorias(callback) {
    $.ajax({
        type: 'GET',
        url: '/Catalogos/GetAllCategorias',
        cache: false,
        success: function (data) { callback(data.data); },
        error: function (xhr, resp, text) { console.log(xhr, resp, text); }
    });
}

// ══════════════════════════════════════════════════════════════════════════
// CÁLCULO BIDIRECCIONAL DE PRECIOS (ITBIS)
// ══════════════════════════════════════════════════════════════════════════
function calcularPrecios(origen) {
    const itbis = parseFloat($('#Itbis').val()) || 0;

    if (origen === 'sinItbis') {
        const precioSin = parsearMoneda($('#PrecioSinItbis').val());
        if (!precioSin) return;

        const monto = precioSin * (itbis / 100);
        const precioVenta = precioSin + monto;

        actualizarCampo('#PrecioVenta', precioVenta);
        actualizarCampo('#MontoItbis', monto);
    }
    else if (origen === 'conItbis') {
        const precioVenta = parsearMoneda($('#PrecioVenta').val());
        if (!precioVenta) return;

        const precioSin = precioVenta / (1 + itbis / 100);
        const monto = precioVenta - precioSin;

        actualizarCampo('#PrecioSinItbis', precioSin);
        actualizarCampo('#MontoItbis', monto);
    }
}

function parsearMoneda(valor) {
    if (!valor) return 0;
    return parseFloat(valor.replace(/[^0-9.]/g, '')) || 0;
}

function actualizarCampo(selector, valor) {
    $(selector).val(valor.toFixed(2));
}

$('#PrecioSinItbis').on('change', function () {
    calcularPrecios('sinItbis');
});

$('#PrecioVenta').on('change', function () {
    calcularPrecios('conItbis');
});

$('#Itbis').on('change', function () {
    const precioSin = parsearMoneda($('#PrecioSinItbis').val());
    if (precioSin > 0) {
        calcularPrecios('sinItbis');
    } else {
        calcularPrecios('conItbis');
    }
});

// ══════════════════════════════════════════════════════════════════════════
// SUCURSALES DEL PRODUCTO (checkbox por sucursal)
// ══════════════════════════════════════════════════════════════════════════
$(document).on('change', '.chkSucursalProducto', function () {
    const sucursalId = $(this).data('sucursal-id');
    const checked = $(this).is(':checked');
    const campos = $(`.campos-stock-${sucursalId}`);
    const card = $(`#card-sucursal-${sucursalId}`);
    const checkEstado = $(`#checkEstado-${sucursalId}`);

    if (checked) {
        campos.show();
        card.addClass('border-primary');
        checkEstado.prop("checked", true);
    } else {
        campos.hide();
        card.removeClass('border-primary');
        checkEstado.prop("checked", false);
    }

    actualizarBadgeSucursales();
});

function actualizarBadgeSucursales() {
    const total = $('.chkSucursalProducto:checked').length;
    $('#badgeSucursalesProducto').text(total);
}

// ══════════════════════════════════════════════════════════════════════════
// FILEPOND — Imágenes del producto
// ══════════════════════════════════════════════════════════════════════════

$(document).on('click', '.btnEliminarImagen', async function () {
    const imagenId = $(this).data('imagen-id');
    const $col = $(this).closest('.imagen-guardada');

    if (!await MensajeEliminar()) return;

    EliminarEntidad(`/Productos/EliminarImagen/${imagenId}`, function (data) {
        // EliminarEntidad llama al callback con un string cuando falla la petición
        if (!data?.success) {
            MensajeVentanaAdvertencia(typeof data === 'string' ? data : data.mensaje);
            return;
        }

        mensajeOk(data.mensaje);
        $col.remove();

        // El servidor promueve la de menor Orden; el DOM ya viene en ese orden
        if (principalServidor === 'e:' + imagenId) {
            const primero = $('#imagenesExistentes .imagen-guardada').first().data('imagen-id');
            principalServidor = primero ? 'e:' + primero : null;
        }
        actualizarSelectorPrincipal();
    });
});

$(document).on('click', '.btnAmpliarImagen', function () {
    const url = $(this).data('url');

    $.confirm({
        title: false,
        ...CONFIG_VENTAJQUERYCONFIRM_MD,
        backgroundDismiss: true,   // cierra al hacer clic fuera de la imagen
        content: `
            <div class="text-center">
                <img src="${url}"
                     style="max-width:100%; max-height:70vh; border-radius:8px;" />
            </div>`,
        buttons: {
            cerrar: {
                text: 'Cerrar',
                btnClass: 'btn-light'
            }
        }
    });
});

FilePond.registerPlugin(
    FilePondPluginFileValidateType,
    FilePondPluginFileValidateSize,
    FilePondPluginImagePreview
);

var pondImagenes = FilePond.create(document.getElementById('inputImagenes'), {
    allowMultiple: true,
    maxFiles: maxDisponible,
    allowReorder: true,
    acceptedFileTypes: ['image/jpeg', 'image/png', 'image/webp'],
    maxFileSize: '5MB',
    labelIdle: maxDisponible > 0
        ? 'Arrastra tus imágenes o <span class="filepond--label-action">Busca</span>'
        : 'Ya tienes el máximo de 5 imágenes',
    disabled: maxDisponible === 0,
    instantUpload: false,
    allowProcess: false,
    credits: false,
    onupdatefiles: () => actualizarSelectorPrincipal()
});

var principalServidor = null;   // 'e:<guid>': la que tiene el flag en la BD
var principalKey = null;   // la elegida en pantalla
var urlsPendientes = {};

// Principal actual del servidor

(function () {
    const id = $('#imagenesExistentes .imagen-guardada').has('input:checked').first().data('imagen-id');
    principalServidor = principalKey = id ? 'e:' + id : null;
})();

function actualizarSelectorPrincipal() {
    const archivos = (typeof pondImagenes !== 'undefined' && pondImagenes) ? pondImagenes.getFiles() : [];
    const guardadas = $('#imagenesExistentes .imagen-guardada').map((i, el) => 'e:' + $(el).data('imagen-id')).get();
    const pendientes = archivos.map(f => 'n:' + f.id);
    const todas = [...guardadas, ...pendientes];
    const hayQueElegir = todas.length > 1;

    // Reparar la selección si apunta a algo que ya no existe
    if (todas.length === 1) principalKey = todas[0];
    else if (!todas.includes(principalKey))
        principalKey = todas.includes(principalServidor) ? principalServidor : null;

    // Guardadas
    $('#imagenesExistentes .imagen-guardada').each(function () {
        const key = 'e:' + $(this).data('imagen-id');
        $(this).find('.principal-radio').toggleClass('d-none', !hayQueElegir);
        $(this).find('input[type=radio]').prop('checked', key === principalKey);
        $(this).find('.principal-opcion').toggleClass('activa', hayQueElegir && key === principalKey);
    });

    // Nuevas
    $('#principalPendientes').toggle(hayQueElegir && archivos.length > 0);
    $('#listaPendientes').html(archivos.map(f => {
        urlsPendientes[f.id] ??= URL.createObjectURL(f.file);
        const key = 'n:' + f.id, marcada = key === principalKey;
        return `<div class="principal-opcion ${marcada ? 'activa' : ''}">
                    <img src="${urlsPendientes[f.id]}" />
                    <label class="principal-radio badge bg-light text-dark border">
                        <input type="radio" name="imagenPrincipal" value="${key}"
                               class="form-check-input me-1" ${marcada ? 'checked' : ''} />Principal
                    </label>
                </div>`;
    }).join(''));

    $('#avisoPrincipal').toggle(hayQueElegir && !principalKey);
}

$(document).on('change', 'input[name="imagenPrincipal"]', function () {
    principalKey = this.value;
    actualizarSelectorPrincipal();
});