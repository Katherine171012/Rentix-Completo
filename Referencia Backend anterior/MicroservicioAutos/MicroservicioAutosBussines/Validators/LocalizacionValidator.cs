using System.Collections.Generic;
using System.Net.Mail;
using MicroservicioAutosBusiness.DTOs.Localizacion;
using MicroservicioAutosDataAccess.Constants;

namespace MicroservicioAutosBusiness.Validators
{
    public static class LocalizacionValidator
    {
    private const int NombreLocalizacionMaxLength = 100;
    private const int DireccionMaxLength = 200;
    private const int TelefonoMaxLength = 20;
    private const int CorreoMaxLength = 120;
    private const int HorarioMaxLength = 120;
    private const int ZonaHorariaMaxLength = 50;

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

        public static IReadOnlyCollection<string> ValidarCreacion(CrearLocalizacionRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.NombreLocalizacion))
                errors.Add("El nombre de la localización es obligatorio.");
        else if (request.NombreLocalizacion.Trim().Length > NombreLocalizacionMaxLength)
            errors.Add($"El nombre de la localización no puede superar {NombreLocalizacionMaxLength} caracteres.");

            if (request.IdCiudad <= 0)
                errors.Add("La ciudad es obligatoria.");

            if (string.IsNullOrWhiteSpace(request.DireccionLocalizacion))
                errors.Add("La dirección es obligatoria.");
        else if (request.DireccionLocalizacion.Trim().Length > DireccionMaxLength)
            errors.Add($"La dirección no puede superar {DireccionMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.TelefonoContacto))
                errors.Add("El teléfono de contacto es obligatorio.");
        else if (request.TelefonoContacto.Trim().Length > TelefonoMaxLength)
            errors.Add($"El teléfono de contacto no puede superar {TelefonoMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CorreoContacto))
                errors.Add("El correo de contacto es obligatorio.");
        else if (request.CorreoContacto.Trim().Length > CorreoMaxLength)
            errors.Add($"El correo de contacto no puede superar {CorreoMaxLength} caracteres.");
        else if (!CorreoValido(request.CorreoContacto))
            errors.Add("El correo de contacto no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.HorarioAtencion))
                errors.Add("El horario de atención es obligatorio.");
        else if (request.HorarioAtencion.Trim().Length > HorarioMaxLength)
            errors.Add($"El horario de atención no puede superar {HorarioMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ZonaHoraria))
                errors.Add("La zona horaria es obligatoria.");
        else if (request.ZonaHoraria.Trim().Length > ZonaHorariaMaxLength)
            errors.Add($"La zona horaria no puede superar {ZonaHorariaMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
                errors.Add("El usuario creador es obligatorio.");

            return errors.AsReadOnly();
        }

        public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarLocalizacionRequest request)
        {
            var errors = new List<string>();

            if (request.IdLocalizacion <= 0)
                errors.Add("El ID de la localización no es válido.");

            if (string.IsNullOrWhiteSpace(request.NombreLocalizacion))
                errors.Add("El nombre es obligatorio.");
            else if (request.NombreLocalizacion.Trim().Length > NombreLocalizacionMaxLength)
                errors.Add($"El nombre de la localización no puede superar {NombreLocalizacionMaxLength} caracteres.");

            if (request.IdCiudad <= 0)
                errors.Add("La ciudad es obligatoria.");

            if (string.IsNullOrWhiteSpace(request.DireccionLocalizacion))
                errors.Add("La dirección es obligatoria.");
            else if (request.DireccionLocalizacion.Trim().Length > DireccionMaxLength)
                errors.Add($"La dirección no puede superar {DireccionMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.TelefonoContacto))
                errors.Add("El teléfono de contacto es obligatorio.");
            else if (request.TelefonoContacto.Trim().Length > TelefonoMaxLength)
                errors.Add($"El teléfono de contacto no puede superar {TelefonoMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.CorreoContacto))
                errors.Add("El correo de contacto es obligatorio.");
            else if (request.CorreoContacto.Trim().Length > CorreoMaxLength)
                errors.Add($"El correo de contacto no puede superar {CorreoMaxLength} caracteres.");
            else if (!CorreoValido(request.CorreoContacto))
                errors.Add("El correo de contacto no tiene un formato válido.");

            if (string.IsNullOrWhiteSpace(request.HorarioAtencion))
                errors.Add("El horario de atención es obligatorio.");
            else if (request.HorarioAtencion.Trim().Length > HorarioMaxLength)
                errors.Add($"El horario de atención no puede superar {HorarioMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.ZonaHoraria))
                errors.Add("La zona horaria es obligatoria.");
            else if (request.ZonaHoraria.Trim().Length > ZonaHorariaMaxLength)
                errors.Add($"La zona horaria no puede superar {ZonaHorariaMaxLength} caracteres.");

            if (string.IsNullOrWhiteSpace(request.EstadoLocalizacion))
                errors.Add("El estado es obligatorio.");
            else if (!string.Equals(request.EstadoLocalizacion, CatalogoEstados.Activo, StringComparison.OrdinalIgnoreCase) &&
                     !string.Equals(request.EstadoLocalizacion, CatalogoEstados.Inactivo, StringComparison.OrdinalIgnoreCase))
                errors.Add("El estado debe ser ACT o INA.");

            return errors.AsReadOnly();
        }
    }
}
