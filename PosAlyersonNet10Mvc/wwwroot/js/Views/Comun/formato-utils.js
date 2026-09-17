/**
 * Formatea un valor numérico como moneda dominicana (RD$), usando el formato
 * de Intl.NumberFormat para el locale 'es-DO'. Si el valor es null/undefined
 * o no es un número válido, devuelve "RD$ 0.00".
 * @param {number} valor - Valor numérico a formatear.
 * @returns {string} - Valor formateado como moneda, ej: "RD$1,234.50".
 */
function formatoMonedaRD(valor) {
    if (valor == null || isNaN(valor)) return "RD$ 0.00";
    return new Intl.NumberFormat("es-DO", {
        style: "currency",
        currency: "DOP"
    }).format(valor);
}
