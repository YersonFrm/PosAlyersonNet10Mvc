// comun/buscador-productos.js
// Componente Alpine único para los buscadores de productos (Ventas, Cotizaciones, Entradas).
// Se usa desde el partial _BuscadorProductos.cshtml, que arma la configuración.
//
// cfg:
//   url                   endpoint (lo genera Url.Action en el partial)
//   urlImagenes           base de las imágenes, p. ej. '/uploads/'
//   compra                true = muestra PrecioCompra (endpoint BuscarProductosCompra)
//   soloConStock          envía soloConStock=true
//   autoAgregarPorCodigo  si el resultado único coincide exacto con el código de barras, lo selecciona solo
//   requiereSucursal      deshabilita el campo hasta que haya sucursal
//   sucursal              función () => id de sucursal (la define el padre) o null
//   onSeleccionar         función (producto) => { ... } que decide qué hacer con el producto
//   placeholder           texto del campo
//   minCaracteres         por defecto 2
//
// Eventos (opcionales, los usa Ventas):
//   window  'buscador-categoria'   detail = id de categoría (o null) -> lista esa categoría / limpia
//   bubbles 'buscador-escribiendo' se dispara al teclear: el padre puede limpiar su filtro de categoría
function buscadorProductos(cfg = {}) {
    const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' });

    return {
        busqueda: '',
        resultados: [],
        buscado: false,
        compra: !!cfg.compra,
        _seq: 0,
        _porCategoria: false,   // la lista actual viene de un botón de categoría, no de texto
        _tick: 0,   // sube cuando una página no-Alpine avisa que cambió la sucursal

        init() {
            // Si el padre cambia de sucursal, los resultados anteriores ya no son válidos
            this.$watch(() => this.sucursalActual(), () => {
                this._seq++;
                this.busqueda = '';
                this.resultados = [];
                this.buscado = false;
            });
        },

        // ── Estado ───────────────────────────────────────────────────────────
        get minCaracteres() { return cfg.minCaracteres ?? 2; },

        sucursalActual() {
            this._tick;   // dependencia reactiva: permite reaccionar a un <select> fuera de Alpine
            return typeof cfg.sucursal === 'function' ? (cfg.sucursal() || null) : null;
        },

        get habilitado() {
            return !cfg.requiereSucursal || !!this.sucursalActual();
        },

        get placeholder() {
            return this.habilitado
                ? (cfg.placeholder ?? 'Buscar producto por nombre...')
                : 'Selecciona primero una sucursal';
        },

        get sinResultados() {
            return this.buscado
                && this.resultados.length === 0
                && (this._porCategoria || this.busqueda.trim().length >= this.minCaracteres);
        },

        // ── Consulta ─────────────────────────────────────────────────────────
        async _consultar(param, categoriaId = null) {
            const id = ++this._seq;
            const q = new URLSearchParams({ param });
            if (categoriaId) q.set('categoriaId', categoriaId);
            if (cfg.soloConStock) q.set('soloConStock', 'true');
            const sucursal = this.sucursalActual();
            if (sucursal) q.set('sucursalId', sucursal);

            try {
                const res = await fetch(`${cfg.url}?${q.toString()}`);
                const json = await res.json();
                if (id !== this._seq) return null;   // llegó tarde: hay una búsqueda más nueva
                return json.success ? (json.data ?? []) : [];
            } catch {
                return id === this._seq ? [] : null;
            }
        },

        _esCodigo(p, texto) {
            return (p.codigoBarras ?? '').toLowerCase() === texto.toLowerCase();
        },

        async buscar() {
            this._porCategoria = false;
            this.$dispatch('buscador-escribiendo');
            const texto = this.busqueda.trim();
            if (texto.length < this.minCaracteres) {
                this._seq++;
                this.resultados = [];
                this.buscado = false;
                return;
            }

            const datos = await this._consultar(texto);
            if (datos === null) return;

            if (cfg.autoAgregarPorCodigo && datos.length === 1 && this._esCodigo(datos[0], texto)) {
                this.seleccionar(datos[0]);
                return;
            }

            this.resultados = datos;
            this.buscado = true;
        },

        // Enter: lector de código de barras (no espera el debounce)
        async buscarPorCodigo() {
            const texto = this.busqueda.trim();
            if (!texto) return;

            const datos = await this._consultar(texto);
            if (datos === null) return;

            const exacto = datos.find(p => this._esCodigo(p, texto));
            if (exacto) { this.seleccionar(exacto); return; }

            this.resultados = datos;
            this.buscado = true;
        },

        // Lista los productos de una categoría (botones de categoría del POS)
        async cargarCategoria(categoriaId) {
            this.busqueda = '';
            if (!categoriaId) {
                this._seq++;
                this._porCategoria = false;
                this.resultados = [];
                this.buscado = false;
                return;
            }

            const datos = await this._consultar('', categoriaId);
            if (datos === null) return;

            this._porCategoria = true;
            this.resultados = datos;
            this.buscado = true;
        },

        // ── Acciones ─────────────────────────────────────────────────────────
        seleccionar(p) {
            this._seq++;
            this.busqueda = '';
            this.resultados = [];
            this.buscado = false;
            if (typeof cfg.onSeleccionar === 'function') cfg.onSeleccionar(p);
        },

        cerrar() {
            this.resultados = [];
            this.buscado = false;   // sin esto "Sin resultados" quedaba visible al cerrar
            this._porCategoria = false;
        },

        // ── Presentación ─────────────────────────────────────────────────────
        precioMostrado(p) {
            return this.compra ? p.precioCompra : p.precioVenta;
        },

        formatear(valor) {
            return formatoMoneda.format(valor ?? 0);
        },

        urlImagen(ruta) {
            return (cfg.urlImagenes ?? '/uploads/') + String(ruta).replace(/^\/+/, '');
        }
    };
}