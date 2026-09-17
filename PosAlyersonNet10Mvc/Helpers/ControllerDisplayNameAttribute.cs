using Microsoft.AspNetCore.Mvc;

namespace PosAlyersonNet10Mvc.Helpers;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ControllerDisplayNameAttribute : Attribute
{
    public string Name { get; }
    public string? Area { get; }
    public int Orden { get; set; }
    public bool VisibleOn { get; set; }
    public ControllerDisplayNameAttribute(string name, string area = "", int orden = 0, bool visible = true)
    {
        Name = name;
        Area = area;
        Orden = orden;
        VisibleOn = visible;
    }

}
