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
    public string? SelectedValue { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (Items == null) return;

        var grupos = Items.GroupBy(i => i.Group?.Name).ToList();
        var sb = new StringBuilder();

        foreach (var grupo in grupos)
        {
            if (grupo.Key != null)
                sb.AppendLine($"<optgroup label=\"{grupo.Key}\">");

            foreach (var item in grupo)
            {
                var selected = item.Selected || item.Value == SelectedValue ? "selected" : "";
                var disabled = item.Disabled ? "disabled" : "";
                sb.AppendLine($"<option value=\"{item.Value}\" {selected} {disabled}>{item.Text}</option>");
            }

            if (grupo.Key != null)
                sb.AppendLine("</optgroup>");
        }

        output.Content.AppendHtml(sb.ToString());
    }
}