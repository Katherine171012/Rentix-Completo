using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.UsuarioRol;

namespace MicroservicioAutosBusiness.Validators
{
    public static class UsuarioRolValidator
    {
        public static IReadOnlyCollection<string> ValidarAsignacion(AsignarRolUsuarioRequest request)
        {
            var errors = new List<string>();

            if (request.IdUsuario <= 0)
                errors.Add("El ID de usuario no es válido.");

            if (request.IdRol <= 0)
                errors.Add("El ID de rol no es válido.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario que realiza la asignación es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarEliminacion(int idUsuarioRol)
        {
            var errors = new List<string>();

            if (idUsuarioRol <= 0)
                errors.Add("El ID de la relación usuario-rol no es válido.");

            return errors.AsReadOnly();
        }
    }
}
