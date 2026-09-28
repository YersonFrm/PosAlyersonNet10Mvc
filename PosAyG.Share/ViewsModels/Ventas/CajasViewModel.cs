using PosAyG.Dominio.Enums;
using PosAyG.Share.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.Ventas;

public class CajasViewModel
{
    public Guid Id { get; set; }

    [Display(Name = "Sucursales:")]
    public Guid SucursalId { get; set; }

    [Display(Name = "Nombre:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(100, ErrorMessage = "Máximo 100 caracteres")]
    public string Nombre { get; set; }

    [Display(Name = "Usuario:")]
    public Guid? UsuarioId { get; set; }
    public decimal FondoApertura { get; set; } = 0;

    [Display(Name = "Estado:")]
    public CajasEstadoEnum Estado { get; set; } = CajasEstadoEnum.Cerrada;
    public DateTime? Apertura { get; set; } = null;
    public DateTime? Cierre { get; set; } = null;
    public IEnumerable<SelectListItem>? ListaUsuarios { get; set; }
    public IEnumerable<SelectListItem>? ListaSucursales { get; set; }
    public List<CajaSucursalViewModel>? Cajas { get; set; }
    public bool MostrarSucursales { get; set; }

}

public class CajaSucursalViewModel
{
    public Guid SucursalId { get; set; }
    public Guid? UsuarioId { get; set; }
    public string Nombre { get; set; }
    public CajasEstadoEnum Estado { get; set; } = CajasEstadoEnum.Cerrada;

}
