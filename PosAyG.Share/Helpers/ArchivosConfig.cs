namespace PosAyG.Share.Helpers;

public class ArchivosConfig
{
    public string RutaBase { get; set; } = string.Empty;
    public int MaxSizeMb { get; set; } = 5;
    public string[] ExtensionesPermitidas { get; set; } = { ".jpg", ".jpeg", ".png", ".webp" };
}
