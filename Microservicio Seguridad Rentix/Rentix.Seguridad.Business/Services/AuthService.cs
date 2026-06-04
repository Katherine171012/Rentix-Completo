using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Auth;
using Rentix.Seguridad.Business.Exceptions;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.Business.Validators;
using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataManagement.Interfaces;

using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioDataService _usuarioDataService;
    private readonly IUsuarioRolDataService _usuarioRolDataService;
    private readonly IRolDataService _rolDataService;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly IUnitOfWork _uow;

    public AuthService(
        IUsuarioDataService usuarioDataService,
        IUsuarioRolDataService usuarioRolDataService,
        IRolDataService rolDataService,
        ITokenService tokenService,
        IPasswordHasherService passwordHasherService,
        IUnitOfWork uow)
    {
        _usuarioDataService = usuarioDataService;
        _usuarioRolDataService = usuarioRolDataService;
        _rolDataService = rolDataService;
        _tokenService = tokenService;
        _passwordHasherService = passwordHasherService;
        _uow = uow;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var validationErrors = LoginValidator.ValidarLogin(request);
        if (validationErrors.Count > 0)
            throw new ValidationException("Errores de validación en el login", validationErrors);

        var usuario = await _usuarioDataService.ObtenerPorUsernameIgnoreCaseAsync(request.Username, cancellationToken);
        var estadoActivo = string.Equals(usuario?.EstadoUsuario, UsuarioEstados.Activo, StringComparison.OrdinalIgnoreCase);

        if (usuario == null || !usuario.Activo || !estadoActivo || usuario.EsEliminado)
            throw new UnauthorizedBusinessException("Credenciales inválidas o usuario inactivo.");

        var verify = _passwordHasherService.VerifyPassword(
            password: request.Password,
            storedHash: usuario.PasswordHash,
            storedSalt: usuario.PasswordSalt);

        if (!verify.Verified)
            throw new UnauthorizedBusinessException("Credenciales inválidas.");

        if (verify.NeedsUpgrade && verify.UpgradedHash is not null)
        {
            await _usuarioDataService.ActualizarPasswordAsync(
                usuario.IdUsuario,
                verify.UpgradedHash.PasswordHash,
                verify.UpgradedHash.PasswordSalt,
                "LOGIN_PASSWORD_UPGRADE",
                cancellationToken);
        }

        var usuarioRoles = await _usuarioRolDataService.ListarPorUsuarioAsync(usuario.IdUsuario, cancellationToken);
        var roles = usuarioRoles
            .Where(ur => ur.Activo && !ur.EsEliminado && !string.IsNullOrWhiteSpace(ur.NombreRol))
            .Select(ur => ur.NombreRol!.Trim().ToUpperInvariant())
            .Distinct()
            .ToList();

        if (roles.Count == 0)
            throw new UnauthorizedBusinessException("Credenciales inválidas o usuario sin roles.");

        var (token, expiration) = _tokenService.GenerateToken(usuario.IdUsuario, usuario.Username, usuario.Correo, roles);

        return new LoginResponse
        {
            IdUsuario = usuario.IdUsuario,
            Username = usuario.Username,
            Correo = usuario.Correo,
            Activo = usuario.Activo,
            Token = token,
            ExpirationUtc = expiration,
            Roles = roles.AsReadOnly()
        };
    }

    public async Task<DataOperationResult<RegisterUsuarioResponse>> RegisterUsuarioAsync(
        RegisterUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var errores = RegisterUsuarioValidator.Validar(request).ToList();
        if (errores.Count > 0)
            return DataOperationResult<RegisterUsuarioResponse>.Fail("Validación", errores);

        var usernameTrim = request.Username.Trim();
        var correoNorm = request.Correo.Trim().ToLowerInvariant();
        var nombreRol = string.IsNullOrWhiteSpace(request.NombreRol)
            ? RolesAplicacion.Cliente
            : request.NombreRol.Trim().ToUpperInvariant();

        if (await _usuarioDataService.ObtenerPorIdClienteAsync(request.IdCliente, cancellationToken) != null)
            return DataOperationResult<RegisterUsuarioResponse>.Fail(
                "Este cliente ya tiene una cuenta registrada.",
                new[] { "Inicie sesión o use recuperación de acceso." });

        if (await _usuarioDataService.ObtenerPorUsernameIgnoreCaseAsync(usernameTrim, cancellationToken) != null)
            return DataOperationResult<RegisterUsuarioResponse>.Fail(
                "El nombre de usuario ya está en uso.",
                new[] { "Elija otro nombre de usuario." });

        if (await _usuarioDataService.ObtenerPorCorreoIgnoreCaseAsync(correoNorm, cancellationToken) != null)
            return DataOperationResult<RegisterUsuarioResponse>.Fail(
                "El correo ya está registrado.",
                new[] { "Utilice otro correo o recupere su cuenta." });

        try
        {
            var payload = await _uow.ExecuteInTransactionAsync(async () =>
            {
                var rol = await _rolDataService.ObtenerActivoPorNombreNormalizadoAsync(nombreRol, cancellationToken);
                if (rol == null)
                    throw new InvalidOperationException($"El rol «{nombreRol}» no existe o no está activo en el sistema.");

                var hashed = _passwordHasherService.HashPassword(request.Password);
                var usuarioModel = new UsuarioDataModel
                {
                    IdCliente = request.IdCliente,
                    UsuarioGuid = Guid.NewGuid(),
                    Username = usernameTrim,
                    Correo = correoNorm,
                    PasswordHash = hashed.PasswordHash,
                    PasswordSalt = hashed.PasswordSalt,
                    EstadoUsuario = UsuarioEstados.Activo,
                    EsEliminado = false,
                    Activo = true,
                    FechaRegistroUtc = DateTime.UtcNow,
                    CreadoPorUsuario = "AUTH_REGISTER",
                    RowVersion = 1
                };

                var usuario = await _usuarioDataService.CrearAsync(usuarioModel, cancellationToken);

                var urModel = new UsuarioRolDataModel
                {
                    IdUsuario = usuario.IdUsuario,
                    IdRol = rol.IdRol,
                    EstadoUsuarioRol = UsuarioRolEstados.Activo,
                    EsEliminado = false,
                    Activo = true,
                    FechaRegistroUtc = DateTime.UtcNow,
                    CreadoPorUsuario = "AUTH_REGISTER",
                    RowVersion = 1
                };
                await _usuarioRolDataService.CrearAsync(urModel, cancellationToken);

                return new RegisterUsuarioResponse
                {
                    IdUsuario = usuario.IdUsuario,
                    IdCliente = request.IdCliente,
                    Username = usuario.Username,
                    Correo = usuario.Correo
                };
            }, cancellationToken);

            var (token, expiration) = _tokenService.GenerateToken(
                payload.IdUsuario,
                payload.Username,
                payload.Correo,
                new[] { nombreRol });

            payload.Token = token;
            payload.ExpirationUtc = expiration;
            payload.Roles = new[] { nombreRol }.AsReadOnly();

            return DataOperationResult<RegisterUsuarioResponse>.Ok(payload, "Registro exitoso.");
        }
        catch (InvalidOperationException ex)
        {
            return DataOperationResult<RegisterUsuarioResponse>.Fail(ex.Message, new[] { ex.Message });
        }
        catch (DbUpdateException)
        {
            return DataOperationResult<RegisterUsuarioResponse>.Fail(
                "No se pudo completar el registro por restricción de datos únicos.",
                new[] { "Verifique usuario, correo o si el cliente ya tiene cuenta vinculada." });
        }
    }
}
