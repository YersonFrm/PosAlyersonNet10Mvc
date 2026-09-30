using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PosAyG.Dominio.Helpers;

namespace PosAlyersonNet10Mvc.Helpers;

public abstract class BaseController : Controller
{
    //[    protected ActionResult CustomResponse(ModelStateDictionary modelState)
    //    {
    //        var query = from state in modelState
    //                    from stateValue in modelState.Values
    //                    from error in stateValue.Errors
    //                    where state.Value.Errors.Count > 0
    //                    select $"{state.Key}: {error.ErrorMessage}";

    //        return Json(new
    //        {
    //            success = false,
    //            mensaje = $"**Verificar datos: " + string.Join(Environment.NewLine, query)
    //        });
    //    }



    //    protected ActionResult CustomResponse<T>(ValidationResult<T> resultado)
    //    {
    //        return Json(new
    //        {
    //            success = resultado.IsValid,
    //            data = resultado.Data,
    //            mensaje = resultado.IsValid
    //                ? "Registro guardado correctamente"
    //                : string.Join("\n", resultado.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
    //            errores = resultado.Errors.Select(e => e.ErrorMessage)
    //        });
    //    }]


    /// <summary>
    /// Envuelve el resultado de una operación de negocio (Crear/Editar/etc.)
    /// que pasó por FluentValidation, en el contrato JSON estándar.
    /// </summary>
    protected ActionResult CustomResponse<T>(ValidationResult<T> resultado)
    {
        return Json(new JsonResponse<T>
        {
            Success = resultado.IsValid,
            Data = resultado.Data,
            Mensaje = resultado.IsValid
                ? "Registro guardado correctamente"
                : string.Join("\n", resultado.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
            Errores = resultado.Errors.Select(e => e.ErrorMessage)
        });
    }

    protected ActionResult CustomResponse(ValidationResult resultado)
    {
        return Json(new JsonResponse<ValidationResult>
        {
            Success = resultado.IsValid,
            Mensaje = resultado.IsValid
            ? "Registro guardado correctamente"
            : string.Join("\n", resultado.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),
            Errores = resultado.Errors.Select(e => e.ErrorMessage)
        });
    }

    /// <summary>
    /// Sobrecarga para el ModelState inválido (ya la tendrás en algún lado —
    /// la incluyo para que quede unificada bajo el mismo contrato).
    /// </summary>
    protected ActionResult CustomResponse(ModelStateDictionary modelState)
    {
        var errores = modelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .ToList();

        return Json(new JsonResponse<object>
        {
            Success = false,
            Data = null,
            Mensaje = string.Join("\n", errores),
            Errores = errores
        });
    }

    /// <summary>
    /// Envuelve datos de solo lectura (consultas simples, sin validación de negocio)
    /// en el mismo contrato JSON estándar, marcando siempre Success = true.
    /// </summary>
    protected ActionResult CustomResponse<T>(T data, string mensaje = "")
    {
        return Json(new JsonResponse<T>
        {
            Success = true,
            Data = data,
            Mensaje = mensaje,
            Errores = Enumerable.Empty<string>()
        });
    }

    /// <summary>
    /// Para el caso "no encontrado" o error simple sin pasar por ValidationResult.
    /// </summary>
    protected ActionResult CustomResponseError(string mensaje)
    {
        return Json(new JsonResponse<object>
        {
            Success = false,
            Data = null,
            Mensaje = mensaje,
            Errores = new[] { mensaje }
        });
    }


}

