using FluentValidation.Results;

namespace PosAyG.Dominio.Helpers;

public class ValidationResult<T>
{
    public ValidationResult() { }

    public ValidationResult(IEnumerable<ValidationFailure> errores)
    {
        Errors = errores.ToList();
    }

    public bool IsValid => Errors.Count == 0;
    public List<ValidationFailure> Errors { get; set; } = [];
    public T? Data { get; set; }
}
