(function () {
    $(document).ready(function () {
        $("input").attr("autocomplete", "off");
        cargarProductos();
        inicializarEventos();
    });

    // ── Estado de selección persistente ──────────────────────────────────────────
    var todosLosProductos = [];
    var productosFiltrados = [];
    var productosSeleccionados = new Set();
    var paginaActual = 1;
    var porPagina = 10;

    // ══════════════════════════════════════════════════════════════════════════
    // CARGAR PRODUCTOS
    // ══════════════════════════════════════════════════════════════════════════
    function cargarProductos() {
        $.get('/Ventas/Descuentos/ProductosParaMasivo', function (data) {
            todosLosProductos = data;
            productosFiltrados = data;
            renderizarTabla();
            renderizarPaginacion();
        });
    }

    // ══════════════════════════════════════════════════════════════════════════
    // RENDERIZAR TABLA
    // ══════════════════════════════════════════════════════════════════════════
    function renderizarTabla() {
        const $body = $('#tbProductosBody').empty();

        if (!productosFiltrados.length) {
            $body.append(`<tr><td colspan="${esSuperAdmin || permisosEspeciales.verReporteTodasSucursales ? 7 : 6}"
                          class="text-center text-muted py-3">
                          No hay productos disponibles</td></tr>`);
            return;
        }

        const inicio = (paginaActual - 1) * porPagina;
        const fin = inicio + porPagina;
        const productosPagina = productosFiltrados.slice(inicio, fin);

        productosPagina.forEach(p => {
            const deshabilitado = p.tieneDescuento;
            const fmtPrecio = formatear(p.precioVenta);
            const precioDescuento = calcularPrecioDescuento(p.precioVenta);
            const fmtDescuento = precioDescuento !== null ? formatear(precioDescuento) : '-';
            const estaSeleccionado = productosSeleccionados.has(p.id);

            // ← Columna sucursal solo si tiene permiso
            const columnaSucursal = (esSuperAdmin || permisosEspeciales.gestionarSucursalesAsignadas)
                ? `<td><span class="badge bg-info-subtle text-info">
                        <i class="ti ti-building me-1"></i>${p.nombreSucursal ?? '—'}
                   </span></td>`
                : '';

            $body.append(`
            <tr class="${deshabilitado ? 'table-secondary text-muted' : ''}"
                data-id="${p.id}"
                data-precio="${p.precioVenta}"
                data-tiene-descuento="${deshabilitado}">
                <td class="text-center">
                    <input type="checkbox"
                           class="form-check-input chkProducto"
                           data-id="${p.id}"
                           ${deshabilitado ? 'disabled' : ''}
                           ${estaSeleccionado && !deshabilitado ? 'checked' : ''} />
                </td>
                <td>${p.nombre}</td>
                ${columnaSucursal}
                <td>${p.categoria ?? '-'}</td>
                <td class="text-end">${fmtPrecio}</td>
                <td class="text-end tdPrecioDescuento fw-semibold text-success">
                    ${deshabilitado
                    ? '<span class="text-muted small">Ya tiene descuento</span>'
                    : fmtDescuento}
                </td>
                <td class="text-center">
                    ${deshabilitado
                    ? '<span class="badge bg-warning text-dark">Con descuento</span>'
                    : '<span class="badge bg-light text-dark">Disponible</span>'}
                </td>
            </tr>`);
        });

        actualizarContador();
        sincronizarChkTodos();
        renderizarPaginacion();
    }

    // ══════════════════════════════════════════════════════════════════════════
    // PAGINACIÓN
    // ══════════════════════════════════════════════════════════════════════════
    function renderizarPaginacion() {
        const totalPaginas = Math.ceil(productosFiltrados.length / porPagina);
        const $paginacion = $('#paginacionProductos').empty();

        if (totalPaginas <= 1) return;

        const inicio = (paginaActual - 1) * porPagina + 1;
        const fin = Math.min(paginaActual * porPagina, productosFiltrados.length);
        $('#infoPaginacion').text(`Mostrando ${inicio}–${fin} de ${productosFiltrados.length} productos`);

        $paginacion.append(`
            <li class="page-item ${paginaActual === 1 ? 'disabled' : ''}">
                <a class="page-link" href="#" data-pagina="${paginaActual - 1}">
                    <i class="ti ti-chevron-left"></i>
                </a>
            </li>`);

        const rango = 2;
        const desde = Math.max(1, paginaActual - rango);
        const hasta = Math.min(totalPaginas, paginaActual + rango);

        if (desde > 1) {
            $paginacion.append(`<li class="page-item"><a class="page-link" href="#" data-pagina="1">1</a></li>`);
            if (desde > 2)
                $paginacion.append(`<li class="page-item disabled"><span class="page-link">…</span></li>`);
        }

        for (let i = desde; i <= hasta; i++) {
            $paginacion.append(`
                <li class="page-item ${i === paginaActual ? 'active' : ''}">
                    <a class="page-link" href="#" data-pagina="${i}">${i}</a>
                </li>`);
        }

        if (hasta < totalPaginas) {
            if (hasta < totalPaginas - 1)
                $paginacion.append(`<li class="page-item disabled"><span class="page-link">…</span></li>`);
            $paginacion.append(`<li class="page-item"><a class="page-link" href="#" data-pagina="${totalPaginas}">${totalPaginas}</a></li>`);
        }

        $paginacion.append(`
            <li class="page-item ${paginaActual === totalPaginas ? 'disabled' : ''}">
                <a class="page-link" href="#" data-pagina="${paginaActual + 1}">
                    <i class="ti ti-chevron-right"></i>
                </a>
            </li>`);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // EVENTOS
    // ══════════════════════════════════════════════════════════════════════════
    function inicializarEventos() {
        $('input[name="tipodescuento"]').on('change', function () {
            $('#prefijoValor').text($(this).val() === 'Porcentaje' ? '%' : 'RD$');
            recalcularPrecios();
        });

        $('#valorDescuento').on('input', function () {
            recalcularPrecios();
        });

        $('#buscadorProducto').on('input', function () {
            const q = $(this).val().toLowerCase();
            productosFiltrados = todosLosProductos.filter(p =>
                p.nombre.toLowerCase().includes(q) ||
                p.nombreSucursal.toLowerCase().includes(q) ||
                (p.categoria && p.categoria.toLowerCase().includes(q))
            );
            paginaActual = 1;
            renderizarTabla();
        });

        $('#chkSeleccionarTodos').on('change', function () {
            const checked = $(this).is(':checked');

            productosFiltrados.forEach(p => {
                if (p.tieneDescuento) return;

                if (checked) {
                    productosSeleccionados.add(p.id);
                } else {
                    productosSeleccionados.delete(p.id);
                }
            });

            $('.chkProducto:not(:disabled)').prop('checked', checked);
            actualizarContador();
        });

        $(document).on('change', '.chkProducto', function () {
            const id = $(this).data('id');

            if ($(this).is(':checked')) {
                productosSeleccionados.add(id);
            } else {
                productosSeleccionados.delete(id);
            }

            actualizarContador();

            const totalDisponibles = $('.chkProducto:not(:disabled)').length;
            const totalChecked = $('.chkProducto:not(:disabled):checked').length;
            $('#chkSeleccionarTodos').prop('checked', totalDisponibles === totalChecked);
        });
    }

    // ══════════════════════════════════════════════════════════════════════════
    // CÁLCULOS
    // ══════════════════════════════════════════════════════════════════════════
    function calcularPrecioDescuento(precioVenta) {
        const valor = parseFloat($('#valorDescuento').val()) || 0;
        const tipo = $('input[name="tipodescuento"]:checked').val();

        if (!valor) return null;

        if (tipo === 'Porcentaje') {
            if (valor > 100) return null;
            return precioVenta - (precioVenta * valor / 100);
        } else {
            if (valor >= precioVenta) return null;
            return precioVenta - valor;
        }
    }

    function recalcularPrecios() {
        $('#tbProductosBody tr').each(function () {
            if ($(this).data('tiene-descuento') === true) return;

            const precioVenta = parseFloat($(this).data('precio')) || 0;
            const precio = calcularPrecioDescuento(precioVenta);
            $(this).find('.tdPrecioDescuento').text(precio !== null ? formatear(precio) : '-');
        });
    }

    function actualizarContador() {
        const total = productosSeleccionados.size;
        $('#contadorSeleccionados').text(
            `${total} producto${total !== 1 ? 's' : ''} seleccionado${total !== 1 ? 's' : ''}`
        );
    }

    function sincronizarChkTodos() {
        const disponibles = productosFiltrados.filter(p => !p.tieneDescuento);

        if (!disponibles.length) {
            $('#chkSeleccionarTodos').prop('checked', false).prop('disabled', true);
            return;
        }

        $('#chkSeleccionarTodos').prop('disabled', false);

        const todosSeleccionados = disponibles.every(p => productosSeleccionados.has(p.id));
        $('#chkSeleccionarTodos').prop('checked', todosSeleccionados);
    }

    // ══════════════════════════════════════════════════════════════════════════
    // GUARDAR
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on('click', '#btnGuardar_masivo', async function (e) {
        e.preventDefault();
        e.stopImmediatePropagation();

        let valido = true;

        const valor = parseFloat($('#valorDescuento').val()) || 0;
        const tipo = $('input[name="tipodescuento"]:checked').val();

        if (!valor || valor <= 0) {
            $('#errorValor').text('El valor debe ser mayor a 0.').show();
            valido = false;
        } else if (tipo === 'Porcentaje' && valor > 100) {
            $('#errorValor').text('El porcentaje no puede ser mayor a 100%.').show();
            valido = false;
        } else {
            $('#errorValor').hide();
        }

        const fecha = $('#fechaExpiracion').val();
        if (!fecha) {
            $('#errorFecha').text('La fecha de expiración es obligatoria.').show();
            valido = false;
        } else {
            $('#errorFecha').hide();
        }

        const productoSucursalIds = Array.from(productosSeleccionados);

        if (!productoSucursalIds.length) {
            $('#errorProductos').show();
            valido = false;
        } else {
            $('#errorProductos').hide();
        }

        if (!valido) return;

        btnGuardar_masivo.start();

        $.ajax({
            url: '/Ventas/Descuentos/GuardarMasivo',
            method: 'POST',
            contentType: 'application/json',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            data: JSON.stringify({
                tipo: tipo,
                valor: valor,
                fechaExpiracion: fecha,
                productoSucursalIds: productoSucursalIds
            }),
            success: function (res) {
                if (res?.success) {
                    mensajeOk(res.mensaje);
                    vistaDescuentos.close();
                } else {
                    MensajeVentanaError(res.mensaje);
                }
            },
            error: function () {
                MensajeVentanaError('Error de conexión.');
            },
            complete: function () {
                btnGuardar_masivo.stop();
            }
        });
    });

    $(document).on('click', '#btnCancelar_masivo', function (e) {
        e.preventDefault();
        e.stopImmediatePropagation();
        vistaDescuentos.close();
    });

    // ══════════════════════════════════════════════════════════════════════════
    // PAGINACIÓN — EVENTOS
    // ══════════════════════════════════════════════════════════════════════════
    $(document).on('click', '#paginacionProductos .page-link', function (e) {
        e.preventDefault();
        const pagina = parseInt($(this).data('pagina'));
        const totalPaginas = Math.ceil(productosFiltrados.length / porPagina);
        if (!pagina || pagina < 1 || pagina > totalPaginas) return;
        paginaActual = pagina;
        renderizarTabla();
    });

    $('#selectPorPagina').on('change', function () {
        porPagina = parseInt($(this).val());
        paginaActual = 1;
        renderizarTabla();
    });

    // ══════════════════════════════════════════════════════════════════════════
    // UTILIDAD
    // ══════════════════════════════════════════════════════════════════════════
    function formatear(valor) {
        return new Intl.NumberFormat('es-DO', {
            style: 'currency', currency: 'DOP'
        }).format(valor ?? 0);
    }
})();