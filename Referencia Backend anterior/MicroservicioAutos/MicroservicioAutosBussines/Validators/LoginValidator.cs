using System.Collections.Generic;
using MicroservicioAutosBusiness.DTOs.Auth;

namespace MicroservicioAutosBusiness.Validators
{
    public static class LoginValidator
    {
        public static IReadOnlyCollection<string> ValidarLogin(LoginRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.Username))
                errors.Add("El nombre de usuario es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.Password))
                errors.Add("La contraseña es obligatoria.");

            return errors.AsReadOnly();
        }
    }
}
