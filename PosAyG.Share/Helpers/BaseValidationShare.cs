using PosAyG.Dominio.Helpers;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;

namespace PosAyG.Share.Helpers;

public abstract class BaseValidationShare
{
    protected async Task<ValidationResult<T>> EjecutarAsync<T>(Func<ValidationResult<T>, Task> accion)
    {
        var resultado = new ValidationResult<T>();

        try
        {
            await accion(resultado);
        }
        catch (DbUpdateConcurrencyException)
        {
            resultado.Errors.Add(new ValidationFailure("Concurrencia",
                "El registro fue modificado por otro usuario, intente nuevamente"));
        }
        catch (DbUpdateException ex)
        {
            if (ex.InnerException?.Message.Contains("UNIQUE") == true ||
                ex.InnerException?.Message.Contains("duplicate") == true)
                resultado.Errors.Add(new ValidationFailure("Duplicado",
                    "Ya existe un registro con esos datos"));
            else
                resultado.Errors.Add(new ValidationFailure("BaseDatos",
                    $"Error en base de datos: {ex.InnerException?.Message ?? ex.Message}"));
        }
        catch (Exception ex)
        {
            resultado.Errors.Add(new ValidationFailure("Error",
                $"Ocurrió un error inesperado: {ex.Message}"));
        }

        return resultado;
    }

}
