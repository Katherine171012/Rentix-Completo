using Rentix.Clientes.Business.DTOs.Cliente;

namespace Rentix.Clientes.Business.Validators;

public static class ClienteValidator
{
    public static IReadOnlyCollection<string> ValidarCreacion(CrearClienteRequest request)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.TipoIdentificacion))
            errors.Add("El tipo de identificación es obligatorio.");
        else if (request.TipoIdentificacion.Trim().Length > 20)
            errors.Add("El tipo de identificación no puede superar 20 caracteres.");
        if (string.IsNullOrWhiteSpace(request.NumeroIdentificacion))
            errors.Add("El número de identificación es obligatorio.");
        else if (request.NumeroIdentificacion.Trim().Length > 30)
            errors.Add("El número de identificación no puede superar 30 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.RazonSocial) && request.RazonSocial.Trim().Length > 200)
            errors.Add("La razón social no puede superar 200 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Nombres))
            errors.Add("Los nombres son obligatorios.");
        else if (request.Nombres.Trim().Length > 160)
            errors.Add("Los nombres no pueden superar 160 caracteres.");
        if (!string.IsNullOrWhiteSpace(request.Apellidos) && request.Apellidos.Trim().Length > 160)
            errors.Add("Los apellidos no pueden superar 160 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Correo))
            errors.Add("El correo es obligatorio.");
        else if (request.Correo.Trim().Length > 150)
            errors.Add("El correo no puede superar 150 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Telefono))
            errors.Add("El teléfono es obligatorio.");
        else if (request.Telefono.Trim().Length > 30)
            errors.Add("El teléfono no puede superar 30 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Direccion))
            errors.Add("La dirección es obligatoria.");
        else if (request.Direccion.Trim().Length > 250)
            errors.Add("La dirección no puede superar 250 caracteres.");
        if (string.IsNullOrWhiteSpace(request.ServicioOrigen))
            errors.Add("El servicio de origen es obligatorio.");
        else if (request.ServicioOrigen.Trim().Length > 50)
            errors.Add("El servicio de origen no puede superar 50 caracteres.");
        return errors.AsReadOnly();
    }

    public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarClienteRequest request)
    {
        var errors = new List<string>();
        if (request.IdCliente <= 0)
            errors.Add("El ID del cliente no es válido.");
        if (request.IdCliente > 0)
            errors.AddRange(ValidarCreacion(new CrearClienteRequest
            {
                TipoIdentificacion = request.TipoIdentificacion,
                NumeroIdentificacion = request.NumeroIdentificacion,
                RazonSocial = request.RazonSocial,
                Nombres = request.Nombres,
                Apellidos = request.Apellidos,
                Correo = request.Correo,
                Telefono = request.Telefono,
                Direccion = request.Direccion,
                ServicioOrigen = request.ServicioOrigen
            }));
        if (!string.IsNullOrWhiteSpace(request.ModificacionIp) && request.ModificacionIp.Trim().Length > 45)
            errors.Add("La IP de modificación no puede superar 45 caracteres.");
        return errors.AsReadOnly();
    }
}
