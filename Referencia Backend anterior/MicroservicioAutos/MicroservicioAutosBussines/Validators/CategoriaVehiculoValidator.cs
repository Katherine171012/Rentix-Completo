using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.CategoriaVehiculo;

namespace MicroservicioAutosBusiness.Validators
{
    public static class CategoriaVehiculoValidator
    {
    private const int NombreCategoriaMaxLength = 100;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearCategoriaVehiculoRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombreCategoria))
                errors.Add("El nombre de la categoría es obligatorio.");
        else if (request.NombreCategoria.Trim().Length > NombreCategoriaMaxLength)
            errors.Add($"El nombre de la categoría no puede superar {NombreCategoriaMaxLength} caracteres.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarCategoriaVehiculoRequest request)
        {
            var errors = new List<string>();

            if (request.IdCategoria <= 0)
                errors.Add("El ID de la categoría no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreCategoria))
                errors.Add("El nombre de la categoría es obligatorio.");
            else if (request.NombreCategoria.Trim().Length > NombreCategoriaMaxLength)
                errors.Add($"El nombre de la categoría no puede superar {NombreCategoriaMaxLength} caracteres.");

            return errors.AsReadOnly();
        }
    }
}
