using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.ReservaExtra;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ReservaExtraValidator
    {
        public static IReadOnlyCollection<string> ValidarAgregacion(AgregarReservaExtraRequest request)
        {
            var errors = new List<string>();

            if (request.RxeIdReserva <= 0)
                errors.Add("El ID de la reserva no es válido.");

            if (request.RxeIdExtra <= 0)
                errors.Add("El ID del extra no es válido.");

            if (request.RxeCantidad <= 0)
                errors.Add("La cantidad debe ser mayor a cero.");

            if (request.RxePrecioPorDia <= 0)
                errors.Add("El precio por día del extra debe ser mayor a cero.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarEliminacion(int idReservaXExtra)
        {
            var errors = new List<string>();

            if (idReservaXExtra <= 0)
                errors.Add("El ID de la relación reserva-extra no es válido.");

            return errors.AsReadOnly();
        }
    }
}
