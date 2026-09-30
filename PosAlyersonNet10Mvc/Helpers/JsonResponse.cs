namespace PosAlyersonNet10Mvc.Helpers;

public class JsonResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public IEnumerable<string> Errores { get; set; } = Enumerable.Empty<string>();
}
