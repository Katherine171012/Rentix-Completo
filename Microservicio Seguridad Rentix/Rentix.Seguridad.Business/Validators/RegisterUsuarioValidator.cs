using Rentix.Seguridad.Business.DTOs.Auth;

namespace Rentix.Seguridad.Business.Validators;

public static class RegisterUsuarioValidator
{
    public static IReadOnlyCollection<string> Validar(RegisterUsuarioRequest request)
    {
        var errors = new List<string>();
        if (request.IdCliente <= 0)
            errors.Add("El identificador de cliente es obligatorio.");
        errors.AddRange(UsuarioValidator.ValidarPoliticaContrasena(request.Password));
        if (string.IsNullOrWhiteSpace(request.Username))
            errors.Add("El nombre de usuario es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Correo))
            errors.Add("El correo electrónico es obligatorio.");
        else if (!UsuarioValidator.CorreoElectronicoValido(request.Correo))
            errors.Add("El correo electrónico no tiene un formato válido.");
        return errors.AsReadOnly();
    }
}
