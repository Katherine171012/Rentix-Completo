using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Ciudad;

namespace MicroservicioAutosBusiness.Validators
{
    public static class CiudadValidator
    {
    private const int NombreCiudadMaxLength = 100;
    private const int MaxPageSize = 200;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearCiudadRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombreCiudad))
                errors.Add("El nombre de la ciudad es obligatorio.");
        else if (request.NombreCiudad.Trim().Length > NombreCiudadMaxLength)
            errors.Add($"El nombre de la ciudad no puede superar {NombreCiudadMaxLength} caracteres.");

            if (request.IdPais <= 0)
                errors.Add("El país es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarCiudadRequest request)
        {
            var errors = new List<string>();

            if (request.IdCiudad <= 0)
                errors.Add("El ID de la ciudad no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreCiudad))
                errors.Add("El nombre de la ciudad es obligatorio.");
            else if (request.NombreCiudad.Trim().Length > NombreCiudadMaxLength)
                errors.Add($"El nombre de la ciudad no puede superar {NombreCiudadMaxLength} caracteres.");

            if (request.IdPais <= 0)
                errors.Add("El país es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarFiltro(CiudadFiltroRequest filtro)
        {
            var errors = new List<string>();

            if (filtro.PageNumber <= 0)
                errors.Add("El número de página debe ser mayor a cero.");

            if (filtro.PageSize <= 0)
                errors.Add("El tamaño de página debe ser mayor a cero.");
            else if (filtro.PageSize > MaxPageSize)
                errors.Add($"El tamaño de página no puede superar {MaxPageSize}.");

            return errors.AsReadOnly();
        }
    }
}
