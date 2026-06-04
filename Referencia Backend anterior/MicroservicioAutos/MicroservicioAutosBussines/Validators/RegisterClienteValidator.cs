using System.Collections.Generic;
using System.Linq;
using MicroservicioAutosBusiness.DTOs.Auth;
using MicroservicioAutosBusiness.DTOs.Cliente;
using MicroservicioAutosBusiness.DTOs.Usuario;

namespace MicroservicioAutosBusiness.Validators
{
    public static class RegisterClienteValidator
    {
        public static IReadOnlyList<string> ValidarUsuario(RegisterClienteRequest request)
        {
            var errors = new List<string>();
            var synthetic = new CrearUsuarioRequest
            {
                Username = request.Username,
                Correo = request.Correo,
                Password = request.Password,
                CreadoPorUsuario = "ECOMMERCE_REGISTER"
            };
            errors.AddRange(UsuarioValidator.ValidarCreacion(synthetic));
            return errors;
        }

        public static IReadOnlyList<string> ValidarDatosClienteNuevo(RegisterClienteRequest request)
        {
            var correoCliente = string.IsNullOrWhiteSpace(request.CliCorreoElectronico)
                ? request.Correo
                : request.CliCorreoElectronico!;

            var crear = new CrearClienteRequest
            {
                CliNombres = request.CliNombres ?? string.Empty,
                CliApellidos = request.CliApellidos ?? string.Empty,
                CliRazonSocial = request.CliRazonSocial,
                CliTipoIdentificacion = request.CliTipoIdentificacion,
                CliNumeroIdentificacion = request.CliNumeroIdentificacion,
                CliCorreoElectronico = correoCliente,
                CliTelefono = request.CliTelefono ?? string.Empty,
                CliDireccion = request.CliDireccion,
                CliEsPersonaJuridica = request.CliEsPersonaJuridica,
                CliCreadoPorUsuario = "ECOMMERCE_REGISTER"
            };

            return ClienteValidator.ValidarCreacion(crear).ToList();
        }

        public static IReadOnlyList<string> ValidarIdentificacionPresente(RegisterClienteRequest request)
        {
            var digitos = ClienteValidator.SoloDigitosIdentificacion(request.CliNumeroIdentificacion);
            if (string.IsNullOrEmpty(digitos))
                return new List<string> { "El número de identificación es obligatorio (solo dígitos)." };
            if (string.IsNullOrWhiteSpace(request.CliTipoIdentificacion))
                return new List<string> { "El tipo de identificación es obligatorio." };
            return new List<string>();
        }
    }
}
