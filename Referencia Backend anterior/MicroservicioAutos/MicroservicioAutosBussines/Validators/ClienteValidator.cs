using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using MicroservicioAutosBusiness.DTOs.Cliente;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ClienteValidator
    {
    private const int NombresMaxLength = 50;
    private const int ApellidosMaxLength = 50;
    private const int RazonSocialMaxLength = 150;
    private const int CorreoMaxLength = 100;
    private const int TelefonoMaxLength = 20;
    private const int DireccionMaxLength = 150;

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

        /// <summary>Solo dígitos para validar longitud cédula/RUC.</summary>
        public static string SoloDigitosIdentificacion(string numero) =>
            new string((numero ?? string.Empty).Where(char.IsDigit).ToArray());

        public static IReadOnlyCollection<string> ValidarCreacion(CrearClienteRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.CliTipoIdentificacion))
                errors.Add("El tipo de identificación es obligatorio.");
            else
            {
                var tipo = request.CliTipoIdentificacion.Trim();
                if (request.CliEsPersonaJuridica)
                {
                    if (!ClienteTiposIdentificacion.EsTipoPersonaJuridica(tipo))
                        errors.Add("Para persona jurídica el tipo de identificación debe ser RUC.");
                }
                else if (!ClienteTiposIdentificacion.EsTipoPersonaNatural(tipo))
                    errors.Add("Para persona natural el tipo de identificación debe ser CED o CI.");
            }

            var digitos = SoloDigitosIdentificacion(request.CliNumeroIdentificacion);
            if (string.IsNullOrEmpty(digitos))
                errors.Add("El número de identificación es obligatorio (solo dígitos).");
            else if (!request.CliEsPersonaJuridica && digitos.Length != 10)
                errors.Add("La cédula debe tener exactamente 10 dígitos.");
            else if (request.CliEsPersonaJuridica && digitos.Length != 13)
                errors.Add("El RUC debe tener exactamente 13 dígitos.");

            if (!request.CliEsPersonaJuridica)
            {
                if (string.IsNullOrWhiteSpace(request.CliNombres))
                    errors.Add("Los nombres son obligatorios para personas naturales.");
                else if (request.CliNombres.Trim().Length > NombresMaxLength)
                    errors.Add($"Los nombres no pueden superar {NombresMaxLength} caracteres.");
                if (string.IsNullOrWhiteSpace(request.CliApellidos))
                    errors.Add("Los apellidos son obligatorios para personas naturales.");
                else if (request.CliApellidos.Trim().Length > ApellidosMaxLength)
                    errors.Add($"Los apellidos no pueden superar {ApellidosMaxLength} caracteres.");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.CliRazonSocial))
                    errors.Add("La razón social es obligatoria para personas jurídicas.");
                else if (request.CliRazonSocial.Trim().Length > RazonSocialMaxLength)
                    errors.Add($"La razón social no puede superar {RazonSocialMaxLength} caracteres.");
            }

            if (string.IsNullOrWhiteSpace(request.CliCorreoElectronico))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.CliCorreoElectronico.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoElectronicoValido(request.CliCorreoElectronico))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.CliTelefono))
                errors.Add("El teléfono es obligatorio.");
            else if (request.CliTelefono.Trim().Length > TelefonoMaxLength)
                errors.Add($"El teléfono no puede superar {TelefonoMaxLength} caracteres.");

            if (!string.IsNullOrWhiteSpace(request.CliDireccion) &&
                request.CliDireccion.Trim().Length > DireccionMaxLength)
                errors.Add($"La dirección no puede superar {DireccionMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CliCreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarClienteRequest request, bool esPersonaJuridica)
        {
            var errors = new List<string>();

            if (request.IdCliente <= 0)
                errors.Add("El ID del cliente no es válido.");

            if (!esPersonaJuridica)
            {
                if (string.IsNullOrWhiteSpace(request.CliNombres))
                    errors.Add("Los nombres son obligatorios.");
                else if (request.CliNombres.Trim().Length > NombresMaxLength)
                    errors.Add($"Los nombres no pueden superar {NombresMaxLength} caracteres.");
                if (string.IsNullOrWhiteSpace(request.CliApellidos))
                    errors.Add("Los apellidos son obligatorios.");
                else if (request.CliApellidos.Trim().Length > ApellidosMaxLength)
                    errors.Add($"Los apellidos no pueden superar {ApellidosMaxLength} caracteres.");
            }
            else
            {
                if (string.IsNullOrWhiteSpace(request.CliRazonSocial))
                    errors.Add("La razón social es obligatoria.");
                else if (request.CliRazonSocial.Trim().Length > RazonSocialMaxLength)
                    errors.Add($"La razón social no puede superar {RazonSocialMaxLength} caracteres.");
            }

            if (string.IsNullOrWhiteSpace(request.CliCorreoElectronico))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.CliCorreoElectronico.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoElectronicoValido(request.CliCorreoElectronico))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.CliTelefono))
                errors.Add("El teléfono es obligatorio.");
            else if (request.CliTelefono.Trim().Length > TelefonoMaxLength)
                errors.Add($"El teléfono no puede superar {TelefonoMaxLength} caracteres.");

            if (!string.IsNullOrWhiteSpace(request.CliDireccion) &&
                request.CliDireccion.Trim().Length > DireccionMaxLength)
                errors.Add($"La dirección no puede superar {DireccionMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CliEstado))
                errors.Add("El estado es obligatorio.");
            else
            {
                var estadoNormalizado = ClienteEstados.Normalizar(request.CliEstado);
                if (!string.Equals(estadoNormalizado, ClienteEstados.Activo, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(estadoNormalizado, ClienteEstados.Inactivo, StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add($"El estado debe ser {ClienteEstados.Activo} o {ClienteEstados.Inactivo}.");
                }
            }

            if (string.IsNullOrWhiteSpace(request.CliModificadoPorUsuario))
                errors.Add("El usuario modificador es obligatorio.");

            return errors.AsReadOnly();
        }
    }
}
