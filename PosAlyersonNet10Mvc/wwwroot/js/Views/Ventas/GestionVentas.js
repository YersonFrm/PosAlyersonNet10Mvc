
function carrito() {
    return {
        // ── Estado ────────────────────────────────────────────────────────────
        busqueda: '',
        resultados: [],
        busquedaCliente: '',
        referenciaTransferencia: '',
        resultadosCliente: [],
        clienteBuscado: false,
        cliente: null,
        categoriaActiva: null,
        items: [],
        subtotal: 0,
        descuentoGlobal: 0,
        impuestos: 0,
        total: 0,
        metodoPago: 'Efectivo',
        montoEfectivo: 0,
        montoTarjeta: 0,
        cambio: 0,
        procesando: false,
        errorMensaje: '',
        ventaExitosa: false,
        folioGenerado: '',
        cambioFinal: 0,
        ncf: '',
        totalDescuentoProductos: 0,
        totalItbis: 0,
        CotizacionId: this.cotizacionOrigenId ?? null,
        metodos: [
            { valor: 'Efectivo', label: '💵 Efectivo' },
            { valor: 'Tarjeta', label: '💳 Tarjeta' },
            { valor: 'Transferencia', label: '🏦 Transferencia' },
            { valor: 'Mixto', label: '🔀 Mixto' },
            { valor: 'Credito', label: '📋 Crédito' },
        ],

        // ── Init ──────────────────────────────────────────────────────────────
        init() {
            document.addEventListener('click', (e) => {
                // Cerrar resultados de productos
                if (!e.target.closest('.busqueda-productos')) {
                    this.resultados = [];
                }
                // Cerrar resultados de clientes
                if (!e.target.closest('.busqueda-clientes')) {
                    this.resultadosCliente = [];
                }
            });
        },
        // ── Búsqueda de productos ─────────────────────────────────────────────
        async buscarProducto() {
            this.categoriaActiva = null;
            if (this.busqueda.length < 2) { this.resultados = []; return; }

            const res = await fetch(`/Ventas/Ventas/BuscarProductosVentas?param=${encodeURIComponent(this.busqueda)}`);
            const productos = await res.json();
            //this.resultados = await res.json();

            if (productos.length === 1 && productos[0].codigoBarras === this.busqueda) {
                this.agregarProducto(productos[0]);
                this.busqueda = '';
                this.resultados = [];
                return;
            }
            this.resultados = productos;
        },

        async buscarProductoPorCodigo() {
            if (!this.busqueda) return;
            const res = await fetch(`/Ventas/Ventas/BuscarProductosVentas?param=${encodeURIComponent(this.busqueda)}`);
            const productos = await res.json();
            if (productos.length === 1 && productos[0].codigoBarras?.toLowerCase() === this.busqueda.toLowerCase()) {
                this.agregarProducto(productos[0]);
                this.busqueda = '';
                this.resultados = [];
            } else {
                this.resultados = productos;
            }
        },

        async filtrarCategoria(categoriaId) {
            this.categoriaActiva = categoriaId;
            this.busqueda = '';
            const res = await fetch(`/Ventas/Ventas/BuscarProductosVentas?categoriaId=${categoriaId}`);
            this.resultados = await res.json();
        },

        // ── Búsqueda de cliente ───────────────────────────────────────────────
        async buscarCliente() {
            this.clienteBuscado = false;
            if (this.busquedaCliente.length < 2) { this.resultadosCliente = []; return; }
            const res = await fetch(`/Ventas/Ventas/BuscarCliente?param=${encodeURIComponent(this.busquedaCliente)}`);
            this.resultadosCliente = await res.json();
            this.clienteBuscado = true;
        },

        seleccionarCliente(c) {
            this.cliente = c;
            this.busquedaCliente = '';
            this.resultadosCliente = [];
        },

        quitarCliente() {
            this.cliente = null;
            if (this.metodoPago === 'Credito')
                this.metodoPago = 'Efectivo';
        },

        // ── Carrito ───────────────────────────────────────────────────────────
        // ── Descuentos ───────────────────────────────────────────────────────────
        agregarProducto(p)
        {
            this.resultados = [];
            this.resultadosCliente = [];
            this.busqueda = '';

            const existe = this.items.find(i => i.productoId === p.id);
            if (existe) {
                if (existe.cantidad < p.stockActual) {
                    existe.cantidad++;
                    this.recalcularItem(this.items.indexOf(existe));
                    this.flashItem(p.id);
                }
                return;
            }

            // ← Calcular descuento por línea si el producto tiene descuento
            const descuentoUnitario = p.tieneDescuento
                ? (p.precioOriginal - p.precioVenta)
                : 0;

            this.items.push({                
                productoSucursalId: p.productoSucursalId,
                productoId: p.productoId,
                nombre: p.nombre,
                precioUnitario: p.precioVenta,
                precioOriginal: p.precioOriginal ?? p.precioVenta,
                tieneDescuento: p.tieneDescuento,
                porcentajeDescuento: p.porcentajeDescuento,
                stockActual: p.stockActual,
                cantidad: 1,
                descuentoLinea: p.tieneDescuento ? (p.precioOriginal - p.precioVenta) : 0,
                subtotal: p.precioVenta, // ← precio original
                itbis: p.itbis,       // ← porcentaje
                montoItbis: p.montoItbis   // ← monto calculado
            });
            
            this.calcularTotales();
            this.flashItem(p.id);
        },

        // ── Cargar cotización aceptada en el carrito ──────────────────────────────────
        async cargarCotizacion(cotizacionId) {

            if (this.items.length > 0) {
                const confirmado = await MensajePregunta(
                    '¿Reemplazar carrito actual?',
                    'Ya tienes productos en el carrito. Cargar la cotización reemplazará todo lo que tengas agregado.'
                );
                if (!confirmado) return;
            }

            const data = await $.get(`/Ventas/Cotizaciones/ObtenerItemsParaVenta/${cotizacionId}`);

            if (!data.items.length) {
                MensajeVentanaAdvertencia('Esta cotización no tiene productos.');
                return;
            }

            this.items = data.items.map(i => ({
                productoSucursalId: i.productoSucursalId,
                productoId: i.productoId,
                nombre: i.nombre,
                precioUnitario: i.precioUnitario,
                precioOriginal: i.precioOriginal,
                tieneDescuento: false,
                porcentajeDescuento: null,
                stockActual: null,
                cantidad: i.cantidad,
                descuentoLinea: 0,
                subtotal: i.precioUnitario,
                itbis: i.itbis,
                montoItbis: i.montoItbis
            }));

 
            // ← Asignar el cliente completo, igual que hace seleccionarCliente()
            if (data.clientejs) {
                this.cliente = data.clientejs;
            }

            this.cotizacionOrigenId = cotizacionId;

            this.calcularTotales();
            $('#modalCargarCotizacion').modal('hide');
            mensajeOk('Cotización cargada al carrito.');
        },

        // Resalta el item recién agregado por 1 segundo
        flashItem(productoId) {
            this.$nextTick(() => {
                const fila = document.querySelector(`[data-producto="${productoId}"]`);
                if (fila) {
                    fila.classList.add('table-success');
                    setTimeout(() => fila.classList.remove('table-success'), 1000);
                }
            });
        },        //termina aqui

        incrementar(index) {
            const item = this.items[index];
            if (item.cantidad < item.stockActual) {
                item.cantidad++;
                this.recalcularItem(index);
            }
        },

        decrementar(index) {
            const item = this.items[index];
            if (item.cantidad > 1) {
                item.cantidad--;
                this.recalcularItem(index);
            }
        },

        recalcularItem(index) {
            const item = this.items[index];
            item.cantidad = Math.max(1, Math.min(item.cantidad, item.stockActual));

            const descuentoUnitario = item.tieneDescuento
                ? (item.precioOriginal - item.precioUnitario)
                : 0;

            item.descuentoLinea = descuentoUnitario * item.cantidad;
            item.subtotal = item.precioOriginal * item.cantidad;
          
            // ITBIS sobre precio con descuento × cantidad
            const precioConDescuento = item.precioUnitario * item.cantidad;
            item.montoItbis = precioConDescuento * (item.itbis / 100);
            
            this.calcularTotales();
        },

        eliminarItem(index) {
            this.items.splice(index, 1);
            this.calcularTotales();
        },

        limpiarCarrito() {
            this.items = [];
            this.descuentoGlobal = 0;
            this.cliente = null;
            this.calcularTotales();
        },

        //// ── Totales ───────────────────────────────────────────────────────────
        calcularTotales() {
            // Subtotal SIN descuento — para mostrar el precio original
            this.subtotal = this.items.reduce(
                (acc, i) => acc + (i.precioOriginal * i.cantidad), 0
            );

            // Descuento acumulado por productos
            this.totalDescuentoProductos = this.items.reduce(
                (acc, i) => acc + i.descuentoLinea, 0
            );

            // Total ITBIS acumulado
            this.totalItbis = this.items.reduce(
                (acc, i) => acc + i.montoItbis, 0
            );

            // Total = subtotal original - descuento productos - descuento global
            this.total = Math.max(0, this.subtotal - this.totalDescuentoProductos - this.descuentoGlobal);
            this.calcularCambio();
        },

        calcularCambio() {
            // ← Limpiar montos al cambiar método
            if (this.metodoPago === 'Efectivo') {
                this.montoTarjeta = 0;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Tarjeta') {
                this.montoEfectivo = 0;
                this.montoTarjeta = this.total;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Transferencia') {
                this.montoEfectivo = 0;
                this.montoTarjeta = 0;
            } else if (this.metodoPago === 'Credito') {
                this.montoEfectivo = 0;
                this.montoTarjeta = 0;
                this.referenciaTransferencia = '';
            } else if (this.metodoPago === 'Mixto') {
                this.referenciaTransferencia = '';
            }

            // Calcular cambio
            if (this.metodoPago === 'Efectivo')
                this.cambio = Math.max(0, this.montoEfectivo - this.total);
            else if (this.metodoPago === 'Mixto')
                this.cambio = Math.max(0, (this.montoEfectivo + this.montoTarjeta) - this.total);
            else
                this.cambio = 0;
        },

        // ── Validación ────────────────────────────────────────────────────────
        puededobrar() {
            if (this.items.length === 0) return false;
            if (this.total <= 0) return false;
            if (this.metodoPago === 'Credito' && !this.cliente) return false;
            if (this.metodoPago === 'Credito' && this.cliente &&
                this.total > this.cliente.creditoDisponible) return false;
            if (this.metodoPago === 'Efectivo' && this.montoEfectivo < this.total) return false;
            if (this.metodoPago === 'Mixto' &&
                (this.montoEfectivo + this.montoTarjeta) < this.total) return false;
            if (this.metodoPago === 'Transferencia' && !this.referenciaTransferencia.trim()) return false;
            return true;
        },

        puedecocbrar() { return this.puededobrar(); },
        puedecoobrar() { return this.puededobrar(); },
        puedecocobrar() { return this.puededobrar(); },
        puedecocobrar() { return this.puededobrar(); },
        puedecobrar() { return this.puededobrar(); },

        // ── Procesar venta ────────────────────────────────────────────────────
        async procesarVenta() {
            this.errorMensaje = '';
            this.procesando = true;            
            const payload = {
                clienteId: this.cliente?.id ?? null,
                items: this.items.map(i => ({
                    ProductoSucursalId: i.productoSucursalId,
                    ProductoId: i.productoId,
                    Nombre: i.nombre,
                    PrecioUnitario: i.precioUnitario,
                    Cantidad: i.cantidad,
                    DescuentoLinea: i.descuentoLinea,
                    Itbis: i.itbis,       
                    MontoItbis: i.montoItbis, 
                    Subtotal: i.subtotal
                })),
                Subtotal: this.subtotal,
                DescuentoGlobal: this.descuentoGlobal,
                Impuestos: this.impuestos,
                Total: this.total,
                MetodoPago: this.metodoPago,
                MontoEfectivo: this.montoEfectivo,
                MontoTarjeta: this.montoTarjeta,
                ReferenciaTransferencia: this.referenciaTransferencia,
                NCF: this.ncf,
                DescuentoProductos: this.totalDescuentoProductos,
                Impuestos: this.totalItbis,
                CotizacionId: this.cotizacionOrigenId
            };

            try {
                const res = await fetch('/Ventas/Ventas/ProcesarVenta', {
                    method: 'POST',
                    headers:
                    {
                        'Content-Type': 'application/json',
                        'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                    },
                    body: JSON.stringify(payload)
                });

                const data = await res.json();

                if (data.success)
                {    
                    const cambio = data.cambio > 0
                        ? `<div class="alert alert-success py-2 mt-2">
                               💵 Cambio: <strong>${this.formatear(data.data.cambio)}</strong>
                           </div>`
                        : '';

                    $.confirm({
                        title: false,
                        closeIcon: false,
                        backgroundDismiss: false,
                        typeAnimated: true,
                        columnClass: 'col-md-5 col-md-offset-5',
                        content: `<div class="text-center py-2">
                                    <div style="font-size:4rem; line-height:1;">✅</div>
                                    <h4 class="mt-3 mb-1 fw-bold text-success">¡Venta Completada!</h4>
                                    <hr class="my-3">
                                    <div class="d-flex justify-content-between align-items-center px-3 mb-2">
                                        <span class="text-muted">Folio</span>
                                        <span class="badge bg-dark fs-6">${data.data.folio}</span>
                                    </div>
                                    <div class="d-flex justify-content-between align-items-center px-3 mb-2">
                                        <span class="text-muted">Total cobrado</span>
                                        <span class="fw-bold text-success fs-6">${this.formatear(data.data.total ?? payload.Total)}</span>
                                    </div>
                                    ${cambio}
                                </div>`,
                        buttons: {
                            nuevaVenta: {
                                text: '🛒 Nueva Venta',
                                btnClass: 'btn-success',
                                action: () => {
                                    this.limpiarCarrito();
                                    this.metodoPago = 'Efectivo';
                                    this.montoEfectivo = 0;
                                    this.montoTarjeta = 0;
                                    this.cambio = 0;
                                    this.ncf = '';
                                    this.errorMensaje = '';
                                }
                            },
                            verFactura: {
                                text: '📄 Ver Factura',
                                btnClass: 'btn-outline-primary',
                                action: function () {
                                    window.open(`/Ventas/Ventas/VerFacturaVenta/${data.data.id}`, '_blank');
                                    return false;
                                }
                            },
                            ticket: {
                                text: '🖨️ Ticket',
                                btnClass: 'btn-outline-secondary',
                                action: function () {
                                    const win = window.open(`/Ventas/Ventas/Ticket/${data.data.id}`, '_blank');
                                    win.onload = () => {
                                        win.print();
                                    };
                                    return false;
                                }
                            }
                        }                    });

                }
                else
                {
                    this.errorMensaje = data.mensaje;
                }

            } catch {
                this.errorMensaje = 'Error de conexión. Intenta nuevamente.';
            } finally {
                this.procesando = false;
            }
        },

        // ── Post-venta ────────────────────────────────────────────────────────
        nuevaVenta() {
            this.ventaExitosa = false;  // ← primero esto
            this.cambioFinal = 0;
            this.folioGenerado = '';
            this.referenciaTransferencia = '';
            this.errorMensaje = '';
            this.limpiarCarrito();
            this.metodoPago = 'Efectivo';
            this.montoEfectivo = 0;
            this.montoTarjeta = 0;
            this.cambio = 0;
        },

        imprimirTicket() {
            window.print();
        },

        // ── Helpers ───────────────────────────────────────────────────────────
        formatear(valor) {
            return new Intl.NumberFormat('es-DO', {
                style: 'currency',
                currency: 'DOP'
            }).format(valor ?? 0);
        },

        // ── Formulario de clientes ───────────────────────────────────────────────────────────
        async abrirFormularioCliente(nombreCliente)
        {
            //CREAMOS UNA PROMESA, PARA DEVOLVER UN RESULTO O REJECT
            const resultado = await new Promise((resolve, reject) => {
                vistaClientes = $.confirm({
                    title: '',//'<div class="d-flex align-items-center"><i class="ti ti-building-bank text-primary me-2" style="font-size: 24px;"></i><span class="fw-bold">Mantenimiento de Bancos</span></div>',
                    ...CONFIG_VENTAJQUERYCONFIRM,
                    content: function () {
                        var self = this;
                        return $.ajax({
                            url: '/Clientes/Mantenimiento/',
                            method: 'GET',
                            data: { param: nombreCliente }
                        }).done(function (response) {
                            $('.jconfirm-buttons').hide();
                            self.setContent(response);
                            //resolve();
                        }).fail(function (xhr) {
                            self.setContent(`
                            <div class="alert alert-danger">
                                <i class="ti ti-alert-circle me-2"></i>Hubo un error inesperado
                            </div>`);
                            reject();
                        });
                    },
                    buttons: {},
                    onClose: function () {
                        resolve(null);                  
                    }
                });
            });            

            this.busquedaCliente = nombreCliente;
            this.buscarCliente();
        },
    }
}

$(document).ready(function () {
    $('#btnCerrarCaja').on('click', function () {
        obtenerResumen();
    });
});

// ─── PASO 1: Obtener resumen ───────────────────────────────────────────────────
function obtenerResumen() {
    $('#btnCerrarCaja').prop('disabled', true)
        .find('.menu-text')
        .text('Cerrando..');

    $('#btnCerrarCaja')
        .find('.menu-icon')
        .html('<span class="spinner-border spinner-border-sm"></span>');

    $.ajax({
        url: '/Ventas/Ventas/ObtenerResumen',
        method: 'GET',
        dataType: 'json',
        success: function (res) {
            if (!res.exito) {
                $.alert({ title: 'Error', content: res.mensaje, type: 'red' });

                $('#btnCerrarCaja').prop('disabled', false)
                    .find('.menu-text')
                    .text('Volver a cerrar');

                $('#btnCerrarCaja')
                    .find('.menu-icon')
                    .html('<span class="menu-icon"><i class="ti ti-stack-front"></i></span>');

                return;
            }
            mostrarModalCierre(res.data);
        },
        error: function () {
            $.alert({ title: 'Error', content: 'Error de conexión.', type: 'red' });
            $('#btnCerrarCaja').prop('disabled', false)
                .find('.menu-text')
                .text('Cerrar caja');

            $('#btnCerrarCaja')
                .find('.menu-icon')
                .html('<span class="menu-icon"><i class="ti ti-stack-front"></i></span>');
        }
    });
}

// ─── PASO 2: Modal con resumen + input ────────────────────────────────────────
function mostrarModalCierre(data) {
    const fmt = (val) => new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(val ?? 0);

    // Filas de métodos de pago — solo mostrar los que tienen valor
    let filasPago = '';
    if (data.totalEfectivo > 0) filasPago += filaResumen('💵 Efectivo', fmt(data.totalEfectivo), 'success');
    if (data.totalTarjeta > 0) filasPago += filaResumen('💳 Tarjeta', fmt(data.totalTarjeta), 'primary');
    if (data.totalTransferencia > 0) filasPago += filaResumen('🏦 Transferencia', fmt(data.totalTransferencia), 'info');
    if (data.totalCredito > 0) filasPago += filaResumen('📋 Crédito', fmt(data.totalCredito), 'warning');
    if (data.totalMixto > 0) filasPago += filaResumen('🔀 Mixto', fmt(data.totalMixto), 'secondary');

    $.confirm({
        title: false,
        closeIcon: false,
        backgroundDismiss: false,
        typeAnimated: true,
        columnClass: 'col-md-5 col-md-offset-3',
        content: `<div class="py-1">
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
                </div>`,
        onContentReady: function ()
        {
            setTimeout(function () {
                // Aplicar máscara igual que en apertura
                document.querySelectorAll('#efectivoContado[data-mask-format]').forEach(function (el) {
                    var formato = el.getAttribute('data-mask-format');
                    Inputmask(formato).mask(el);
                });
                document.getElementById('efectivoContado').focus();
            }, 300);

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


                    // ✅ Verificar si hay faltante antes de cerrar
                    const diferencia = efectivo - data.efectivoEsperado;

                    if (diferencia < 0) {
                        // Hay faltante — pedir confirmación
                        $('.jconfirm').remove();
                        $('body').removeClass('jconfirm-noscroll');

                        const fmt = (val) => new Intl.NumberFormat('es-DO', {
                            style: 'currency', currency: 'DOP'
                        }).format(val);

                        $.confirm({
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
                btnClass: 'btn-outline-secondary',
                action: function () {
                    $('#btnCerrarCaja').prop('disabled', false)
                        .find('.menu-text')
                        .text('Cerrar caja');

                    $('#btnCerrarCaja')
                        .find('.menu-icon')
                        .html('<span class="menu-icon"><i class="ti ti-stack-front"></i></span>');
                }
            }
        }
    });
}

// ─── PASO 3: Cerrar caja ──────────────────────────────────────────────────────
function cerrarCaja(efectivoContado, efectivoEsperado, observaciones = null) {
    $('.jconfirm-buttons .btn-danger, .jconfirm-buttons .btn-warning')
        .prop('disabled', true)
        .text('Cerrando...');

    $.ajax({
        url: '/Ventas/Ventas/CerrarCaja',
        method: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            efectivoContado: efectivoContado,
            observaciones: observaciones
        }),
        success: function (res) {
            if (res.success) {
                mostrarResultadoCierre(res.data);
            } else {                
                $.alert({ title: 'Error', content: res.mensaje, type: 'red' });
                $('.jconfirm-buttons .btn-danger')
                    .prop('disabled', false)
                    .text('🔒 Cerrar Caja');
            }
        },
        error: function () {
            $.alert({ title: 'Error', content: 'Error de conexión.', type: 'red' });
            $('.jconfirm-buttons .btn-danger')
                .prop('disabled', false)
                .text('🔒 Cerrar Caja');
        }
    });
}

// ─── PASO 4: Resultado del cierre ─────────────────────────────────────────────
function mostrarResultadoCierre(res) {
    const fmt = (val) => new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(val ?? 0);
    const diferencia = res.diferencia;
    const esSobrante = diferencia > 0;
    const esFaltante = diferencia < 0;

    const colorDif = esSobrante ? 'success' : esFaltante ? 'danger' : 'secondary';
    const iconoDif = esSobrante ? '📈' : esFaltante ? '📉' : '✅';
    const textoDif = esSobrante ? 'Sobrante' : esFaltante ? 'Faltante' : 'Sin diferencia';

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
                    Hay un faltante en caja. Reporta al administrador.
                </div>` : ''}
            </div>
        `,
        buttons: {
            finalizar: {
                text: '✅ Finalizar Turno',
                btnClass: `btn-${esFaltante ? 'warning' : 'success'} w-100`,
                action: function () {
                    cerrarSesion();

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


// ── Ver / Cargar Cotizaciones Aceptadas ────────────────────────────────────────
$(document).on('click', '#btnVerCotizaciones', function () {
    abrirModalCotizaciones();
});

var vistaCotizacionesVenta;
var todasLasCotizaciones = []; // ← cache en memoria para filtrar sin volver a pedir al servidor

async function abrirModalCotizaciones() {
    vistaCotizacionesVenta = $.confirm({
        title: `<div class="d-flex align-items-start gap-2">
                    <div style="font-size:1.75rem; line-height:1;">📄</div>
                    <div class="text-start">
                        <h5 class="fw-bold mb-0">Cotizaciones Aceptadas</h5>
                        <span class="text-muted fs-4">Selecciona una cotización para cargarla al carrito</span>
                    </div>
            </div>`,
        ...CONFIG_VENTAJQUERYCONFIRM_MD,
        content: function () {
            var self = this;
            return $.get('/Ventas/Cotizaciones/AceptadasPorSucursal')
                .done(function (data) {
                    todasLasCotizaciones = data;
                    self.setContent(renderizarContenidoCotizaciones(data));
                })
                .fail(function () {
                    self.setContent(`
                        <div class="alert alert-danger">
                            <i class="ti ti-alert-circle me-2"></i>
                            Error al cargar las cotizaciones.
                        </div>`);
                });
        },
        buttons: {
            cerrar: {
                text: 'Cerrar',
                btnClass: 'btn-light'
            }
        }
    });
}

function renderizarContenidoCotizaciones(data) {
    return `
        <div class="mb-3">
            <div class="input-group">
                <span class="input-group-text">
                    <i class="ti ti-search"></i>
                </span>
                <input type="text"
                       id="buscadorCotizaciones"
                       class="form-control"
                       placeholder="Buscar por folio o cliente..."
                       autocomplete="off" />
            </div>
        </div>
        <div id="contenedorListaCotizaciones">
            ${renderizarListaCotizaciones(data)}
        </div>
    `;
}

function renderizarListaCotizaciones(data) {
    if (!data || !data.length) {
        return `<div class="text-center text-muted py-5">
                    <i class="ti ti-file-off" style="font-size:48px;"></i>
                    <p class="mb-0 mt-2">No se encontraron cotizaciones.</p>
                </div>`;
    }

    return data.map(c => `
        <div class="card mb-2 cotizacion-item" style="cursor:pointer;" data-id="${c.id}">
            <div class="card-body py-2 px-3 d-flex justify-content-between align-items-center">
                <div>
                    <span class="fw-bold">${c.folio}</span>
                    <span class="text-muted ms-2">${c.nombreCliente ?? 'Consumidor Final'}</span>
                    <br>
                    <small class="text-muted">
                        Emitida: ${new Date(c.fechaEmision).toLocaleDateString('es-DO')} ·
                        Vence: ${new Date(c.fechaVencimiento).toLocaleDateString('es-DO')}
                    </small>
                </div>
                <div class="text-end">
                    <span class="fw-bold text-success">
                        ${new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' }).format(c.total)}
                    </span>
                    <br>
                    <i class="ti ti-arrow-right text-primary"></i>
                </div>
            </div>
        </div>
    `).join('');
}

// ── Filtrado en vivo por folio o cliente ──────────────────────────────────────
$(document).on('input', '#buscadorCotizaciones', function () {
    const termino = $(this).val().toLowerCase().trim();

    const filtradas = !termino
        ? todasLasCotizaciones
        : todasLasCotizaciones.filter(c =>
            (c.folio ?? '').toLowerCase().includes(termino) ||
            (c.nombreCliente ?? '').toLowerCase().includes(termino)
        );

    $('#contenedorListaCotizaciones').html(renderizarListaCotizaciones(filtradas));
});


$(document).on('click', '.cotizacion-item', async function () {
    const cotizacionId = $(this).data('id');

    if (vistaCotizacionesVenta) {
        vistaCotizacionesVenta.close();
    }

    const alpineData = Alpine.$data(document.querySelector('[x-data]'));
    await alpineData.cargarCotizacion(cotizacionId);
});


$('#btnCerrarSession').on('click', function () {
    cerrarSesion();
});