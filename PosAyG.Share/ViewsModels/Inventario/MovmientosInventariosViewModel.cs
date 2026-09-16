using PosAyG.Dominio.Enums;

namespace PosAyG.Share.ViewsModels.Inventario;

public class MovmientosInventariosViewModel
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public MovimientosInventarioEnum Tipo { get; set; }//enums
    public int Cantidad { get; set; }
    public string Motivo { get; set; }
    public Guid UsuarioId { get; set; }
    public TimeSpan Fecha { get; set; }
}
