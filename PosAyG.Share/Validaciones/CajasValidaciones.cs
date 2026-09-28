using FluentValidation;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Ventas;

namespace PosAyG.Share.Validaciones;

public class CajasValidaciones : AbstractValidator<CajasViewModel>
{
    private readonly ISessionServicios _session;

    public CajasValidaciones(ISessionServicios session)
    {
        _session = session;

        var puedeGestionarVarias = _session.IsSuperAdmin ||
                                   _session.PuedeGestionarSucursales;

        if (puedeGestionarVarias)
        {
            // ← Modo masivo: valida la lista
            RuleFor(x => x.Cajas)
                .NotEmpty()
                .WithMessage("Debe agregar al menos una caja.");

            RuleForEach(x => x.Cajas).ChildRules(caja =>
            {
                caja.RuleFor(c => c.Nombre)
                    .NotEmpty()
                    .WithMessage("El nombre de la caja es obligatorio.");

                caja.RuleFor(c => c.SucursalId)
                    .NotEqual(Guid.Empty)
                    .WithMessage("Debe seleccionar una sucursal.");
            });
        }
        else
        {
            // ← Modo individual: valida las propiedades sueltas
            RuleFor(x => x.Nombre)
                .NotEmpty()
                .WithMessage("El nombre de la caja es obligatorio.");

            RuleFor(x => x.SucursalId)
                .NotEqual(Guid.Empty)
                .WithMessage("Debe seleccionar una sucursal.");
        }
    }
}