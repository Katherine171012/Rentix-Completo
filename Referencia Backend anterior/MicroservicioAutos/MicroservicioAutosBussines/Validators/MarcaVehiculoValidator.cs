using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.MarcaVehiculo;

namespace MicroservicioAutosBusiness.Validators
{
    public static class MarcaVehiculoValidator
    {
    private const int NombreMarcaMaxLength = 100;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearMarcaVehiculoRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombreMarca))
                errors.Add("El nombre de la marca es obligatorio.");
        else if (request.NombreMarca.Trim().Length > NombreMarcaMaxLength)
            errors.Add($"El nombre de la marca no puede superar {NombreMarcaMaxLength} caracteres.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarMarcaVehiculoRequest request)
        {
            var errors = new List<string>();

            if (request.IdMarca <= 0)
                errors.Add("El ID de la marca no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreMarca))
                errors.Add("El nombre de la marca es obligatorio.");
            else if (request.NombreMarca.Trim().Length > NombreMarcaMaxLength)
                errors.Add($"El nombre de la marca no puede superar {NombreMarcaMaxLength} caracteres.");

            return errors.AsReadOnly();
        }
    }
}
