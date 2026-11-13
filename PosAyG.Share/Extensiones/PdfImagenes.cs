namespace PosAyG.Share.Extensiones;

public static class PdfImagenes
{
    /// <summary>
    /// Convierte un logo Base64 (con o sin prefijo "data:image/...;base64,") a bytes.
    /// Devuelve null si no hay logo o no es Base64 válido: un logo dañado no debe tumbar el reporte.
    /// </summary>
    public static byte[]? LogoABytes(string? base64)
    {
        if (string.IsNullOrWhiteSpace(base64)) return null;

        var coma = base64.IndexOf(',');
        var limpio = coma >= 0 ? base64[(coma + 1)..] : base64;

        try { return Convert.FromBase64String(limpio.Trim()); }
        catch (FormatException) { return null; }
    }
}