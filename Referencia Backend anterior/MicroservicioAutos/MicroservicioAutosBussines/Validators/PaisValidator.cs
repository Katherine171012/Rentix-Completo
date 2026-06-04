using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Pais;

namespace MicroservicioAutosBusiness.Validators
{
    public static class PaisValidator
    {
    private const int NombrePaisMaxLength = 100;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearPaisRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombrePais))
                errors.Add("El nombre del país es obligatorio.");
        else if (request.NombrePais.Trim().Length > NombrePaisMaxLength)
            errors.Add($"El nombre del país no puede superar {NombrePaisMaxLength} caracteres.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarPaisRequest request)
        {
            var errors = new List<string>();

            if (request.IdPais <= 0)
                errors.Add("El ID del país no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombrePais))
                errors.Add("El nombre del país es obligatorio.");
        else if (request.NombrePais.Trim().Length > NombrePaisMaxLength)
            errors.Add($"El nombre del país no puede superar {NombrePaisMaxLength} caracteres.");

            return errors.AsReadOnly();
        }
    }
}
