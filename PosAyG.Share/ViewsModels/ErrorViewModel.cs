namespace PosAyG.Share.ViewsModels;

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public string? Mensaje { get; set; }
    public string? TipoError { get; set; }
    public string? StackTrace { get; set; }
    public int StatusCode { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
