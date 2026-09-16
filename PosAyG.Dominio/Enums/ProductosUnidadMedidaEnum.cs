using System.ComponentModel.DataAnnotations;

namespace PosAyG.Dominio.Enums;

public enum ProductosUnidadMedidaEnum
{
    None = 0,
    [Display(Name = "Unidad")]
    Unidad,
    [Display(Name = "Kilogramo")]
    Kg,
    [Display(Name = "Gramo")]
    G,
    [Display(Name = "Litro")]
    Litro,
    [Display(Name = "Mililitro")]
    Ml,
    [Display(Name = "Caja")]
    Caja,
    [Display(Name = "Paquete")]
    Paquete,
    [Display(Name = "Docena")]
    Docena,
    [Display(Name = "Par")]
    Par
}
