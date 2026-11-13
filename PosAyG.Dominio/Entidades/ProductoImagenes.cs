namespace PosAyG.Dominio.Entidades;

public class ProductoImagenes
{
    public Guid Id { get; set; }
    public Guid ProductoId { get; set; }
    public string RutaRelativa { get; set; } // ej: "productos/{id}/archivo.jpg"
    public int Orden { get; set; } // para ordenar cuál se muestra primero (portada)
    public DateTime CreadoEn { get; set; }

    public bool EsPrincipal { get; set; }

    // Navegación
    public Productos Producto { get; set; }
}
