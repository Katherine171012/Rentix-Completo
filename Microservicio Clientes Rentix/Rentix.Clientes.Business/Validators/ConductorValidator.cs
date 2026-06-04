using Rentix.Clientes.Business.DTOs.Conductor;
using Rentix.Clientes.DataAccess.Constants;

namespace Rentix.Clientes.Business.Validators;

public static class ConductorValidator
{
    public static bool LicenciaEstaVencida(DateOnly fechaVencimientoLicencia) =>
        fechaVencimientoLicencia < DateOnly.FromDateTime(DateTime.UtcNow);

    public static IReadOnlyCollection<string> ValidarCreacion(CrearConductorRequest request)
    {
        var errors = new List<string>();
        if (!string.IsNullOrWhiteSpace(request.CodigoConductor) && request.CodigoConductor.Trim().Length > 20)
            errors.Add("El código no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(request.TipoIdentificacion))
            errors.Add("El tipo de identificación es obligatorio.");
        else if (request.TipoIdentificacion.Trim().Length > 10)
            errors.Add("El tipo de identificación no puede superar 10 caracteres.");
        if (string.IsNullOrWhiteSpace(request.NumeroIdentificacion))
            errors.Add("El número de identificación es obligatorio.");
        else if (request.NumeroIdentificacion.Trim().Length > 20)
            errors.Add("El número de identificación no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ConNombre1))
            errors.Add("El primer nombre es obligatorio.");
        else if (request.ConNombre1.Trim().Length > 80)
            errors.Add("El primer nombre no puede superar 80 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.ConNombre2) && request.ConNombre2.Trim().Length > 80)
            errors.Add("El segundo nombre no puede superar 80 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ConApellido1))
            errors.Add("El primer apellido es obligatorio.");
        else if (request.ConApellido1.Trim().Length > 80)
            errors.Add("El primer apellido no puede superar 80 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.ConApellido2) && request.ConApellido2.Trim().Length > 80)
            errors.Add("El segundo apellido no puede superar 80 caracteres.");
        if (string.IsNullOrWhiteSpace(request.NumeroLicencia))
            errors.Add("El número de licencia es obligatorio.");
        else if (request.NumeroLicencia.Trim().Length > 30)
            errors.Add("El número de licencia no puede superar 30 caracteres.");
        if (request.EdadConductor < 18)
            errors.Add("La edad del conductor debe ser al menos 18 años.");
        if (string.IsNullOrWhiteSpace(request.ConTelefono))
            errors.Add("El teléfono es obligatorio.");
        else if (request.ConTelefono.Trim().Length > 20)
            errors.Add("El teléfono no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ConCorreo))
            errors.Add("El correo es obligatorio.");
        else if (request.ConCorreo.Trim().Length > 120)
            errors.Add("El correo no puede superar 120 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.OrigenRegistro) && request.OrigenRegistro.Trim().Length > 20)
            errors.Add("El origen de registro no puede superar 20 caracteres.");
        return errors.AsReadOnly();
    }

    public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarConductorRequest request)
    {
        var errors = new List<string>();
        if (request.IdConductor <= 0)
            errors.Add("El ID del conductor no es válido.");
        if (string.IsNullOrWhiteSpace(request.ConNombre1))
            errors.Add("El primer nombre es obligatorio.");
        else if (request.ConNombre1.Trim().Length > 80)
            errors.Add("El primer nombre no puede superar 80 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.ConNombre2) && request.ConNombre2.Trim().Length > 80)
            errors.Add("El segundo nombre no puede superar 80 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ConApellido1))
            errors.Add("El primer apellido es obligatorio.");
        else if (request.ConApellido1.Trim().Length > 80)
            errors.Add("El primer apellido no puede superar 80 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.ConApellido2) && request.ConApellido2.Trim().Length > 80)
            errors.Add("El segundo apellido no puede superar 80 caracteres.");
        if (string.IsNullOrWhiteSpace(request.NumeroLicencia))
            errors.Add("El número de licencia es obligatorio.");
        else if (request.NumeroLicencia.Trim().Length > 30)
            errors.Add("El número de licencia no puede superar 30 caracteres.");
        if (request.EdadConductor < 18)
            errors.Add("La edad del conductor debe ser al menos 18 años.");
        if (string.IsNullOrWhiteSpace(request.ConTelefono))
            errors.Add("El teléfono es obligatorio.");
        else if (request.ConTelefono.Trim().Length > 20)
            errors.Add("El teléfono no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ConCorreo))
            errors.Add("El correo es obligatorio.");
        else if (request.ConCorreo.Trim().Length > 120)
            errors.Add("El correo no puede superar 120 caracteres.");
        if (string.IsNullOrWhiteSpace(request.EstadoConductor))
            errors.Add("El estado del conductor es obligatorio.");
        else if (!EsEstadoConductorValido(request.EstadoConductor))
            errors.Add("El estado del conductor no es válido (use ACT o INA).");
        if (string.IsNullOrWhiteSpace(request.ModificadoPorUsuario))
            errors.Add("El usuario que modifica es obligatorio.");
        return errors.AsReadOnly();
    }

    private static bool EsEstadoConductorValido(string estado)
    {
        var e = estado.Trim();
        return string.Equals(e, ClienteEstados.Activo, StringComparison.OrdinalIgnoreCase)
            || string.Equals(e, ClienteEstados.Inactivo, StringComparison.OrdinalIgnoreCase);
    }
}
