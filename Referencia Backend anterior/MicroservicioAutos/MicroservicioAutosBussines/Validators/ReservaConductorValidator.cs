using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.ReservaConductor;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ReservaConductorValidator
    {
        public static IReadOnlyCollection<string> ValidarAsignacion(AsignarReservaConductorRequest request)
        {
            var errors = new List<string>();

            if (request.RxcIdReserva <= 0)
                errors.Add("El ID de la reserva no es válido.");

            if (request.RxcIdConductor <= 0)
                errors.Add("El ID del conductor no es válido.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarEliminacion(int idReservaXConductor)
        {
            var errors = new List<string>();

            if (idReservaXConductor <= 0)
                errors.Add("El ID de la relación reserva-conductor no es válido.");

            return errors.AsReadOnly();
        }
    }
}
