using Microsoft.AspNetCore.Razor.TagHelpers;
using PosAyG.Share.Helpers;
using System.Text;

namespace PosAlyersonNet10Mvc.TagHelpers;

[HtmlTargetElement("select", Attributes = "cs-items")]
public class SelectTagHelper : TagHelper
{
    [HtmlAttributeName("cs-items")]
    public IEnumerable<SelectListItem>? Items { get; set; }

    [HtmlAttributeName("cs-selected")]
    public object? Selected { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (Items == null) return;

        // Detectar si es lista o valor único
        IEnumerable<string> selectedValues = Selected switch
        {
            IEnumerable<string> lista => lista,
            IEnumerable<Guid> listaGuid => listaGuid.Select(g => g.ToString()),
            IEnumerable<int> listaInt => listaInt.Select(i => i.ToString()),
            IEnumerable<object> listaObj => listaObj.Select(o => o.ToString()!),
            string valor => new[] { valor },
            Guid guid => new[] { guid.ToString() },
            int numero => new[] { numero.ToString() },
            null => Enumerable.Empty<string>(),
            _ => new[] { Selected.ToString()! }
        };

        var grupos = Items.GroupBy(i => i.Group?.Name).ToList();
        var sb = new StringBuilder();

        foreach (var grupo in grupos)
        {
            if (grupo.Key != null)
                sb.AppendLine($"<optgroup label=\"{grupo.Key}\">");

            foreach (var item in grupo)
            {
                var disabled = item.Disabled ? "disabled" : "";
                var selected = item.Selected || selectedValues.Contains(item.Value)
                    ? "selected"
                    : "";

                sb.AppendLine($"<option value=\"{item.Value}\" {selected} {disabled}>{item.Text}</option>");
            }

            if (grupo.Key != null)
                sb.AppendLine("</optgroup>");
        }

        output.Content.AppendHtml(sb.ToString());
    }
}