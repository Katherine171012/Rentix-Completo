using System;
using System.Collections.Generic;
using System.Net.Mail;
using MicroservicioAutosBusiness.DTOs.Conductor;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosBusiness.Validators
{
    public static class ConductorValidator
    {
    private const int NumeroIdentificacionMaxLength = 20;
    private const int NombreMaxLength = 80;
    private const int NumeroLicenciaMaxLength = 30;
    private const int TelefonoMaxLength = 20;
    private const int CorreoMaxLength = 120;

    private static bool CorreoValido(string correo)
    {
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

        public static bool LicenciaEstaVencida(DateOnly fechaVencimientoLicencia) =>
            fechaVencimientoLicencia < DateOnly.FromDateTime(DateTime.UtcNow);

        public static IReadOnlyCollection<string> ValidarCreacion(CrearConductorRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.TipoIdentificacion))
                errors.Add("El tipo de identificación es obligatorio.");

            if (string.IsNullOrWhiteSpace(request.NumeroIdentificacion))
                errors.Add("El número de identificación es obligatorio.");
            else if (request.NumeroIdentificacion.Trim().Length > NumeroIdentificacionMaxLength)
                errors.Add($"El número de identificación no puede superar {NumeroIdentificacionMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ConNombre1))
                errors.Add("El primer nombre es obligatorio.");
            else if (request.ConNombre1.Trim().Length > NombreMaxLength)
                errors.Add($"El primer nombre no puede superar {NombreMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ConApellido1))
                errors.Add("El primer apellido es obligatorio.");
            else if (request.ConApellido1.Trim().Length > NombreMaxLength)
                errors.Add($"El primer apellido no puede superar {NombreMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.NumeroLicencia))
                errors.Add("El número de licencia es obligatorio.");
            else if (request.NumeroLicencia.Trim().Length > NumeroLicenciaMaxLength)
                errors.Add($"El número de licencia no puede superar {NumeroLicenciaMaxLength} caracteres.");

            if (request.FechaVencimientoLicencia == default)
                errors.Add("La fecha de vencimiento de la licencia es obligatoria.");

            if (request.EdadConductor < 18)
                errors.Add("El conductor debe tener al menos 18 años.");

            if (string.IsNullOrWhiteSpace(request.ConTelefono))
                errors.Add("El teléfono es obligatorio.");
            else if (request.ConTelefono.Trim().Length > TelefonoMaxLength)
                errors.Add($"El teléfono no puede superar {TelefonoMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ConCorreo))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.ConCorreo.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoValido(request.ConCorreo))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarConductorRequest request)
        {
            var errors = new List<string>();

            if (request.IdConductor <= 0)
                errors.Add("El ID del conductor no es válido.");

            if (string.IsNullOrWhiteSpace(request.ConNombre1))
                errors.Add("El nombre es obligatorio.");
            else if (request.ConNombre1.Trim().Length > NombreMaxLength)
                errors.Add($"El primer nombre no puede superar {NombreMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ConApellido1))
                errors.Add("El primer apellido es obligatorio.");
            else if (request.ConApellido1.Trim().Length > NombreMaxLength)
                errors.Add($"El primer apellido no puede superar {NombreMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.NumeroLicencia))
                errors.Add("El número de licencia es obligatorio.");
            else if (request.NumeroLicencia.Trim().Length > NumeroLicenciaMaxLength)
                errors.Add($"El número de licencia no puede superar {NumeroLicenciaMaxLength} caracteres.");

            if (request.FechaVencimientoLicencia == default)
                errors.Add("La fecha de vencimiento de la licencia es obligatoria.");

            if (request.EdadConductor < 18)
                errors.Add("El conductor debe tener al menos 18 años.");

            if (string.IsNullOrWhiteSpace(request.ConTelefono))
                errors.Add("El teléfono es obligatorio.");
            else if (request.ConTelefono.Trim().Length > TelefonoMaxLength)
                errors.Add($"El teléfono no puede superar {TelefonoMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ConCorreo))
                errors.Add("El correo electrónico es obligatorio.");
            else if (request.ConCorreo.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo electrónico no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoValido(request.ConCorreo))
                errors.Add("El correo electrónico no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.EstadoConductor))
                errors.Add("El estado es obligatorio.");
            else if (!string.Equals(request.EstadoConductor, CatalogoEstados.Activo, StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(request.EstadoConductor, CatalogoEstados.Inactivo, StringComparison.OrdinalIgnoreCase))
                errors.Add("El estado debe ser ACT o INA.");

            if (string.IsNullOrWhiteSpace(request.ModificadoPorUsuario))
                errors.Add("El usuario que modifica es obligatorio.");

            return errors.AsReadOnly();
        }
    }
}
