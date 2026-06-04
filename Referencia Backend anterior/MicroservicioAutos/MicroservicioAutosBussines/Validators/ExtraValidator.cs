using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Extra;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ExtraValidator
    {
    private const int CodigoExtraMaxLength = 20;
    private const int NombreExtraMaxLength = 100;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearExtraRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.CodigoExtra))
                errors.Add("El código del extra es obligatorio.");
        else if (request.CodigoExtra.Trim().Length > CodigoExtraMaxLength)
            errors.Add($"El código del extra no puede superar {CodigoExtraMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.NombreExtra))
                errors.Add("El nombre del extra es obligatorio.");
        else if (request.NombreExtra.Trim().Length > NombreExtraMaxLength)
            errors.Add($"El nombre del extra no puede superar {NombreExtraMaxLength} caracteres.");

            if (request.ValorFijo <= 0)
                errors.Add("El valor fijo por día debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarExtraRequest request)
        {
            var errors = new List<string>();

            if (request.IdExtra <= 0)
                errors.Add("El ID del extra no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreExtra))
                errors.Add("El nombre es obligatorio.");
            else if (request.NombreExtra.Trim().Length > NombreExtraMaxLength)
                errors.Add($"El nombre del extra no puede superar {NombreExtraMaxLength} caracteres.");

            if (request.ValorFijo <= 0)
                errors.Add("El valor fijo por día debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(request.EstadoExtra))
                errors.Add("El estado es obligatorio.");

            return errors.AsReadOnly();
        }
    }
}
