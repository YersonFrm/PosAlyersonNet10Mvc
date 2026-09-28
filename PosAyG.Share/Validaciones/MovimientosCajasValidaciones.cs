using FluentValidation;
using PosAyG.Dominio.Enums;
using PosAyG.Dominio.Interfaz;
using PosAyG.Share.Ventas.Movimientos;

namespace PosAyG.Share.Validaciones;

public class MovimientosCajasValidaciones : AbstractValidator<RegistrarMovimientoRequest>
{
    private readonly ISessionServicios _session;

    public MovimientosCajasValidaciones(ISessionServicios session)
    {
        _session = session;

        RuleFor(x => x.Concepto)
            .NotEmpty()
            .WithMessage("El concepto es requerido.");

        RuleFor(x => x.Monto)
            .GreaterThan(0)
            .WithMessage("El monto debe ser mayor a cero.");

        RuleFor(x => x.Tipo)
            .Must(tipo => Enum.TryParse<MovimientoCajaTipoEnum>(tipo, out _))
            .WithMessage("Tipo de movimiento no válido.");

        // ← Esta regla no depende del request en absoluto — depende de la sesión.
        //    Se valida SIEMPRE, en cualquier instancia de este request.
        RuleFor(x => x)
            .Must(_ => _session.ObtenerCajaId() != Guid.Empty)
            .WithMessage("No tienes una caja abierta.")
            .OverridePropertyName("Caja");
    }
}
