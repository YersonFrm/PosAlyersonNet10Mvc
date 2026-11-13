namespace PosAyG.Share.ViewsModels.Inventario;

public class ProductoImagenViewModel
{
    public Guid Id { get; set; }
    public string RutaRelativa { get; set; }
    public string UrlCompleta { get; set; } // ← se arma en el backend al consultar, no se guarda en BD
    public int Orden { get; set; }

    // ProductosViewModel
    public Guid? ImagenPrincipalId { get; set; }      // elegida entre las ya guardadas
    public int? ImagenPrincipalIndice { get; set; }  // o posición dentro de ImagenesNuevas
    public bool EsPrincipal { get; set; }
}
