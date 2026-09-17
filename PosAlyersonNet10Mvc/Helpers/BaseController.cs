using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PosAyG.Dominio.Helpers;

namespace PosAlyersonNet10Mvc.Helpers;

public abstract class BaseController : Controller
{
    protected ActionResult CustomResponse(ModelStateDictionary modelState)
    {
        var query = from state in modelState
                    from stateValue in modelState.Values
                    from error in stateValue.Errors
                    where state.Value.Errors.Count > 0
                    select $"{state.Key}: {error.ErrorMessage}";

        return Json(new
        {
            success = false,
            mensaje = $"**Verificar datos: " + string.Join(Environment.NewLine, query)
        });
    }

    protected ActionResult CustomResponse(ValidationResult resultado)
    {
        return Json(new
        {
            success = resultado.IsValid,
            mensaje = resultado.IsValid
            ? "Registro guardado correctamente"
            : string.Join("\n", resultado.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
            errores = resultado.Errors.Select(e => e.ErrorMessage)
        });
    }

    protected ActionResult CustomResponse<T>(ValidationResult<T> resultado)
    {
        return Json(new
        {
            success = resultado.IsValid,
            data = resultado.Data,
            mensaje = resultado.IsValid
            ? "Registro guardado correctamente"
            : string.Join("\n", resultado.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
            errores = resultado.Errors.Select(e => e.ErrorMessage)
        });
    }

    protected ActionResult CustomResponse(object json)
    {
        return Json(new
        {
            json
        });
    }

}

