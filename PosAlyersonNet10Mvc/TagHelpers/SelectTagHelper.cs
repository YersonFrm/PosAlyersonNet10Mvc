using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using PosAyG.Share.Helpers;
using System.Collections;
using System.Text;

namespace PosAlyersonNet10Mvc.TagHelpers;

[HtmlTargetElement("select", Attributes = "cs-items")]
public class SelectTagHelper : TagHelper
{
    [HtmlAttributeName("cs-items")]
    public IEnumerable<SelectListItem>? Items { get; set; }

    [HtmlAttributeName("cs-selected")]
    public object? Selected { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        if (Items == null) return;

        // Detectar si es lista o valor único
        IEnumerable<string> selectedValues = Selected switch
        {
            
            IEnumerable<string> lista => lista,
            IEnumerable<Guid> listaGuid => listaGuid.Select(g => g.ToString()),
            IEnumerable<int> listaInt => listaInt.Select(i => i.ToString()),
            IEnumerable<object> listaObj => listaObj.Select(o => o.ToString()!),

            string valor => string.IsNullOrEmpty(valor)
                                           ? Enumerable.Empty<string>()
                                           : new[] { valor },
            Guid guid => guid == Guid.Empty
                                           ? Enumerable.Empty<string>()
                                           : new[] { guid.ToString() },
            int numero => new[] { numero.ToString() },
            Enum enumValor => new[] { Convert.ToInt32(enumValor).ToString() },
            null => Enumerable.Empty<string>(),

            _ => new[] { Selected.ToString()! }
        };

        // Preservar contenido existente (option por defecto)
        var contenidoExistente = (await output.GetChildContentAsync()).GetContent();

        var grupos = Items.GroupBy(i => i.Group?.Name).ToList();
        var sb = new StringBuilder();

        // Primero el contenido existente
        sb.AppendLine(contenidoExistente);

        foreach (var grupo in grupos)
        {
            if (grupo.Key != null)
                sb.AppendLine($"<optgroup label=\"{grupo.Key}\">");

            foreach (var item in grupo)
            {
                var disabled = item.Disabled ? "disabled" : "";

                var isSelected = item.Selected
                    || selectedValues.Any(v =>
                        string.Equals(v, item.Value, StringComparison.OrdinalIgnoreCase));

                var selected = isSelected ? "selected" : "";

                sb.AppendLine($"<option value=\"{item.Value}\" {selected} {disabled}>{item.Text}</option>");
            }

            if (grupo.Key != null)
                sb.AppendLine("</optgroup>");
        }

        output.Content.SetHtmlContent(sb.ToString());
    }
}