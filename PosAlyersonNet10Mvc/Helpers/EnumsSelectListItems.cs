using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PosAlyersonNet10Mvc.Helpers;

public static class EnumsSelectListItems
{
    public static IEnumerable<SelectListItem> EnumToSelectList<T>() where T : Enum
    {
        return Enum.GetValues(typeof(T))
            .Cast<T>()
            .Where(e => Convert.ToInt32(e) != 0)
            .Select((e, index) => new SelectListItem
            {
                Value = Convert.ToInt32(e).ToString(),
                Text = $"{index + 1}.- {e.GetType()
                                .GetField(e.ToString())
                               ?.GetCustomAttribute<DisplayAttribute>()
                               ?.Name ?? e.ToString()}"
                // si no tiene Display, usa el nombre del enum
            });
    }
    public static IEnumerable<SelectListItem> ToSelectList<T>(
        this IEnumerable<T> lista,
        Func<T, string> text,
        Func<T, string> value,
        bool conIndice = false)
    {
        return lista.Select((item, index) => new SelectListItem
        {
            Text = conIndice ? $"{index + 1}.- {text(item)}" : text(item),
            Value = value(item)
        });
    }
    public static IEnumerable<SelectListItem> ToSelectListAgrupado<T>(
    this IEnumerable<T> lista,
    Func<T, string> text,
    Func<T, string> value,
    Func<T, string> grupo,
    bool conIndice = false)
    {
        var gruposCache = new Dictionary<string, SelectListGroup>();
        var contadorPorGrupo = new Dictionary<string, int>(); // ← contador independiente por grupo

        return lista.Select(item =>
        {
            var nombreGrupo = grupo(item);

            if (!gruposCache.TryGetValue(nombreGrupo, out var selectGroup))
            {
                selectGroup = new SelectListGroup { Name = nombreGrupo };
                gruposCache[nombreGrupo] = selectGroup;
                contadorPorGrupo[nombreGrupo] = 0; // ← inicializa el contador de ese grupo
            }

            // ← Incrementa el contador SOLO de este grupo
            contadorPorGrupo[nombreGrupo]++;
            var indiceEnGrupo = contadorPorGrupo[nombreGrupo];

            return new SelectListItem
            {
                Text = conIndice ? $"{indiceEnGrupo}.- {text(item)}" : text(item),
                Value = value(item),
                Group = selectGroup
            };
        });
    }


}

