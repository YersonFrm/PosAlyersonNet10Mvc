$(document).ready(function () {
    $("input").attr("autocomplete", "off");
})

var CategoriaPadrentrada = new TomSelect('#PadreId', {
    plugins: ['clear_button'],
    placeholder: 'Selecciona una opción...',
    //dropdownParent: 'body',
    copyClassesToDropdown: true,
    create: false,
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
    }
});

$(document).on("click", "#btnGuardar_categorias", async function (e) {
    e.preventDefault();
    e.stopImmediatePropagation();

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
});

$(document).on("click", "#btnCancelar_categorias", function (e) {
    e.preventDefault()
    e.stopImmediatePropagation();
    vistaCategorias.close();
})
