using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Entidades;

public class MovimientosInventarios : ITieneSucursal
{
    [Key]
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public Guid SucursalId { get; set; }
    public Guid UsuarioId { get; set; }
    public MovimientosInventarioEnum Tipo { get; set; }//enums
    public int Cantidad { get; set; }
    public string Motivo { get; set; }
    public DateTime Fecha { get; set; }

    // Navigation
    public Productos? Producto { get; set; }
    public Usuarios? Usuario { get; set; }
    public Sucursales? Sucursal { get; set; }
}
