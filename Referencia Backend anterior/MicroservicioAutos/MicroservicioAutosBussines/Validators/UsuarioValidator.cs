using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using MicroservicioAutosBusiness.DTOs.Usuario;

namespace MicroservicioAutosBusiness.Validators
{
    public static class UsuarioValidator
    {
        public const int UsernameMinLength = 3;
        public const int UsernameMaxLength = 50;
        public const int CorreoMaxLength = 120;
        public const int PasswordMinLength = 10;
        public const int PasswordMaxLength = 128;

        private static readonly Regex UsernameRegex = new(
            @"^[a-zA-Z0-9_.\-]+$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static bool CorreoElectronicoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            try
            {
                _ = new MailAddress(correo.Trim());
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Mínimo 10 caracteres, mayúscula, minúscula, dígito y carácter no alfanumérico.</summary>
        public static IReadOnlyCollection<string> ValidarPoliticaContrasena(string? password)
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add("La contraseña es obligatoria.");
                return errors.AsReadOnly();
            }

            if (password.Length < PasswordMinLength)
                errors.Add($"La contraseña debe tener al menos {PasswordMinLength} caracteres.");
            if (password.Length > PasswordMaxLength)
                errors.Add($"La contraseña no puede superar {PasswordMaxLength} caracteres.");

            if (!password.Any(char.IsUpper))
                errors.Add("La contraseña debe incluir al menos una letra mayúscula.");
            if (!password.Any(char.IsLower))
                errors.Add("La contraseña debe incluir al menos una letra minúscula.");
            if (!password.Any(char.IsDigit))
                errors.Add("La contraseña debe incluir al menos un dígito.");
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                errors.Add("La contraseña debe incluir al menos un carácter especial (no letra ni dígito).");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarCreacion(CrearUsuarioRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.Username))
                errors.Add("El nombre de usuario es obligatorio.");
            else
            {
                var u = request.Username.Trim();
                if (u.Length < UsernameMinLength || u.Length > UsernameMaxLength)
                    errors.Add($"El nombre de usuario debe tener entre {UsernameMinLength} y {UsernameMaxLength} caracteres.");
                else if (!UsernameRegex.IsMatch(u))
                    errors.Add("El nombre de usuario solo puede contener letras, números, punto, guion y guion bajo.");
            }

            if (string.IsNullOrWhiteSpace(request.Correo))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.Correo.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoElectronicoValido(request.Correo))
                errors.Add("El correo electrónico no tiene un formato válido.");

            errors.AddRange(ValidarPoliticaContrasena(request.Password));

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarUsuarioRequest request)
        {
            var errors = new List<string>();

            if (request.IdUsuario <= 0)
                errors.Add("El ID del usuario no es válido.");

            if (string.IsNullOrWhiteSpace(request.Correo))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.Correo.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoElectronicoValido(request.Correo))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.EstadoUsuario))
                errors.Add("El estado del usuario es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarCambioClave(CambiarClaveUsuarioRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.ClaveActual))
                errors.Add("La clave actual es obligatoria.");

            errors.AddRange(ValidarPoliticaContrasena(request.NuevaClave));

            if (!string.IsNullOrWhiteSpace(request.ClaveActual) &&
                !string.IsNullOrWhiteSpace(request.NuevaClave) &&
                string.Equals(request.ClaveActual, request.NuevaClave))
            {
                errors.Add("La nueva clave debe ser diferente de la clave actual.");
            }

            return errors.AsReadOnly();
        }
    }
}
