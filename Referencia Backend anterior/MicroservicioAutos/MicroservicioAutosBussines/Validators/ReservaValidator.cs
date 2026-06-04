using System;
using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Reserva;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ReservaValidator
    {
    private const int ObservacionMaxLength = 250;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearReservaRequest request)
        {
            var errors = new List<string>();
            var ahoraUtc = DateTime.UtcNow;

            if (request.ResIdCliente <= 0)
                errors.Add("El cliente es obligatorio.");

            if (request.ResIdVehiculo <= 0)
                errors.Add("El vehículo es obligatorio.");

            if (request.ResFechaInicio == default)
                errors.Add("La fecha de inicio es obligatoria.");

            if (request.ResFechaFin == default)
                errors.Add("La fecha de fin es obligatoria.");

            if (request.ResFechaFin <= request.ResFechaInicio)
                errors.Add("La fecha de fin debe ser mayor a la fecha de inicio.");

            if (request.ResFechaInicio < ahoraUtc)
                errors.Add("La fecha de inicio no puede estar en el pasado (UTC).");

            if (request.ResPrecioPorDia.HasValue && request.ResPrecioPorDia.Value <= 0)
                errors.Add("Si envía precio por día, debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.ResCreadoPorUsuario))
                errors.Add("El usuario que crea la reserva es obligatorio.");

            if (!string.IsNullOrWhiteSpace(request.ResObservacion) &&
                request.ResObservacion.Trim().Length > ObservacionMaxLength)
                errors.Add($"La observación no puede superar {ObservacionMaxLength} caracteres.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarReservaRequest request)
        {
            var errors = new List<string>();
            var ahoraUtc = DateTime.UtcNow;

            if (request.IdReserva <= 0)
                errors.Add("El ID de la reserva no es válido.");

            if (request.ResFechaFin <= request.ResFechaInicio)
                errors.Add("La fecha de fin debe ser mayor a la fecha de inicio.");

            if (request.ResFechaInicio < ahoraUtc)
                errors.Add("La fecha de inicio no puede estar en el pasado (UTC).");

            if (string.IsNullOrWhiteSpace(request.ResEstado))
                errors.Add("El estado de la reserva es obligatorio.");
            else if (!ReservaEstados.EsValidoParaActualizacionAdministrativa(request.ResEstado))
                errors.Add($"El estado debe ser uno de: {string.Join(", ", ReservaEstados.PermitidosEnActualizacionAdministrativa)}.");

            if (!string.IsNullOrWhiteSpace(request.ResObservacion) &&
                request.ResObservacion.Trim().Length > ObservacionMaxLength)
                errors.Add($"La observación no puede superar {ObservacionMaxLength} caracteres.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarReprogramacion(ReprogramarReservaRequest request)
        {
            var errors = new List<string>();
            var ahoraUtc = DateTime.UtcNow;

            if (request.ResFechaInicio == default)
                errors.Add("La fecha de inicio es obligatoria.");

            if (request.ResFechaFin == default)
                errors.Add("La fecha de fin es obligatoria.");

            if (request.ResFechaFin <= request.ResFechaInicio)
                errors.Add("La fecha de fin debe ser mayor a la fecha de inicio.");

            if (request.ResFechaInicio < ahoraUtc)
                errors.Add("La fecha de inicio no puede estar en el pasado (UTC).");

            return errors.AsReadOnly();
        }
    }
}
