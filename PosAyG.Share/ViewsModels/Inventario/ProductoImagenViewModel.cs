namespace PosAyG.Share.ViewsModels.Inventario;

public class ProductoImagenViewModel
{
    public Guid Id { get; set; }
    public string RutaRelativa { get; set; }
    public string UrlCompleta { get; set; } // ← se arma en el backend al consultar, no se guarda en BD
    public int Orden { get; set; }
}
