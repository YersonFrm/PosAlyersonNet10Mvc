using PosAyG.Dominio.Enums;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class Descuentos
{
    [Key]
    public Guid Id { get; set; }
    public Guid ProductoSucursalId { get; set; }
    public TipoDescuentoEnum Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal PrecioConDescuento { get; set; }
    public DateTime FechaExpiracion { get; set; }
    public bool Estado { get; set; }
    public DateTime CreadoEn { get; set; }

    // Navegación
    public ProductoSucursales? ProductoSucursal { get; set; }
}
