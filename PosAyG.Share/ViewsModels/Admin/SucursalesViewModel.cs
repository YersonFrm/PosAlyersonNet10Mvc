using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PosAyG.Share.ViewsModels.Admin;

public class SucursalesViewModel
{
    public Guid Id { get; set; }

    [DisplayName("Nombre:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Nombre { get; set; } = null!;

    [DisplayName("RNC:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    public string RNC { get; set; }

    [DisplayName("Dirección:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [MaxLength(300, ErrorMessage = "Máximo 300 caracteres.")]
    public string Direccion { get; set; } = null!;

    [DisplayName("Teléfono:")]
    [Required(ErrorMessage = "*Obligatorio")]
    [RegularExpression(@"^\d{3}-\d{3}-\d{4}$",
        ErrorMessage = "Formato requerido: 000-000-0000.")]
    public string Telefono { get; set; } = null!;

    [DisplayName("Email:")]
    [EmailAddress(ErrorMessage = "Formato incorrecto.")]
    public string? Email { get; set; }

    [DisplayName("Slogan:")]
    [MaxLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string? Slogan { get; set; }

    [DisplayName("Logo:")]
    public IFormFile? Logo { get; set; }
    public string? LogoBase64 { get; set; }

    [DisplayName("Cobrar ITBIS:")]
    public bool CobrarItbis { get; set; }

    [DisplayName("% ITBIS:")]
    [Range(0, 100, ErrorMessage = "Debe estar entre 0 y 100.")]
    public decimal PorcentajeItbis { get; set; } = 18;

    [DisplayName("Es Principal:")]
    public bool EsPrincipal { get; set; }

    [DisplayName("Estado:")]
    public bool Estado { get; set; } = true;
}

