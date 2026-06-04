using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Rol;

namespace MicroservicioAutosBusiness.Validators
{
    public static class RolValidator
    {
    private const int NombreRolMaxLength = 50;

        public static IReadOnlyCollection<string> ValidarCreacion(CrearRolRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombreRol))
                errors.Add("El nombre del rol es obligatorio.");
        else if (request.NombreRol.Trim().Length > NombreRolMaxLength)
            errors.Add($"El nombre del rol no puede superar {NombreRolMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarRolRequest request)
        {
            var errors = new List<string>();

            if (request.IdRol <= 0)
                errors.Add("El ID del rol no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreRol))
                errors.Add("El nombre del rol es obligatorio.");
            else if (request.NombreRol.Trim().Length > NombreRolMaxLength)
                errors.Add($"El nombre del rol no puede superar {NombreRolMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.EstadoRol))
                errors.Add("El estado del rol es obligatorio.");

            return errors.AsReadOnly();
        }
    }
}
