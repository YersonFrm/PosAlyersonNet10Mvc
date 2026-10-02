using FluentValidation;
using FluentValidation.Results;
using PosAyG.Dominio.Helpers;

namespace PosAyG.Aplicacion.Helpers;

public abstract class BaseValidationAplicacion
{

    // Con validación — para Add y Update
    protected async Task<ValidationResult> EjecutarAsync<T>(
        T modelo,
        IValidator<T> validator,
        Func<ValidationResult, Task> accion)
    {
        var resultado = new ValidationResult();
        try
        {
            var validacion = await validator.ValidateAsync(modelo);

            if (!validacion.IsValid)
            {
                foreach (var error in validacion.Errors)
                    resultado.Errors.Add(error);

                return resultado;
            }

            await accion(resultado);
        }
        catch (InvalidOperationException ex)
        {
            resultado.Errors.Add(new ValidationFailure("Operacion", ex.Message));
        }
        catch (Exception ex)
        {
            resultado.Errors.Add(new ValidationFailure("Error",
                $"Ocurrió un error inesperado: {ex.Message}"));
        }
        return resultado;
    }

    // Sin validación — para Inactivate, Delete, GetById etc.
    protected async Task<ValidationResult> EjecutarAsync(Func<ValidationResult, Task> accion)
    {
        var resultado = new ValidationResult();
        try
        {
            await accion(resultado);
        }
        catch (InvalidOperationException ex)
        {
            resultado.Errors.Add(new ValidationFailure("Operacion", ex.Message));
        }
        catch (Exception ex)
        {
            resultado.Errors.Add(new ValidationFailure("Error",
                $"Ocurrió un error inesperado: {ex.Message}"));
        }
        return resultado;
    }

    protected async Task<ValidationResult<T>> EjecutarAsync<T>(Func<ValidationResult<T>, Task> accion)
    {
        var resultado = new ValidationResult<T>();

        try
        {
            await accion(resultado);
        }
        catch (InvalidOperationException ex)
        {
            resultado.Errors.Add(new ValidationFailure("Operacion", ex.Message));
        }
        catch (Exception ex)
        {
            resultado.Errors.Add(new ValidationFailure("Error",
                $"Ocurrió un error inesperado: {ex.Message}"));
        }

        return resultado;
    }


}

