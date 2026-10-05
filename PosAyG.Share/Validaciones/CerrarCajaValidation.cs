using FluentValidation;
using PosAyG.Dominio.Interfaz;
using PosAyG.Dominio.Request.Ventas;

namespace PosAyG.Share.Validaciones;

public class CerrarCajaValidation : AbstractValidator<CerrarCajaRequest>
{
    public CerrarCajaValidation(ISessionServicios session)
    {
        When(x => x.CajaId.HasValue
               && x.CajaId != Guid.Empty
               && x.CajaId != session.ObtenerCajaId(), () =>
               {
                   RuleFor(x => x.CajaId)
                       .Must(_ => session.IsSuperAdmin || session.TienePermisoEspecial("cerrar_caja_ajena"))
                       .WithMessage("No tienes permiso para cerrar la caja de otro usuario.");

                   RuleFor(x => x.MotivoCierre)
                       .NotEmpty().WithMessage("El motivo del cierre es obligatorio al cerrar la caja de otro usuario.")
                       .MaximumLength(255);
               });
    }
}
