namespace PosAyG.Share.Helpers;

public class SelectListItem
{
    public string Value { get; set; }
    public string Text { get; set; }
    public bool Selected { get; set; }
    public bool Disabled { get; set; }
    public SelectListGroup? Group { get; set; }

    public SelectListItem() { }

    public SelectListItem(string text, string value)
    {
        Text = text;
        Value = value;
    }

    public SelectListItem(string text, string value, bool selected)
    {
        Text = text;
        Value = value;
        Selected = selected;
    }
}
