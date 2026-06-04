using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Auth;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosBusiness.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioDataService _usuarioDataService;
        private readonly IUsuarioRolDataService _usuarioRolDataService;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasherService _passwordHasherService;
        private readonly IUnitOfWork _uow;

        public AuthService(
            IUsuarioDataService usuarioDataService,
            IUsuarioRolDataService usuarioRolDataService,
            ITokenService tokenService,
            IPasswordHasherService passwordHasherService,
            IUnitOfWork uow)
        {
            _usuarioDataService = usuarioDataService;
            _usuarioRolDataService = usuarioRolDataService;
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

            var estadoActivo = string.Equals(
                usuario?.EstadoUsuario,
                UsuarioEstados.Activo,
                StringComparison.OrdinalIgnoreCase);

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
                usuario.PasswordHash = verify.UpgradedHash.PasswordHash;
                usuario.PasswordSalt = verify.UpgradedHash.PasswordSalt;
                await _usuarioDataService.ActualizarAsync(usuario, cancellationToken);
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

        public async Task<DataOperationResult<RegisterClienteResponse>> RegisterClienteAsync(
            RegisterClienteRequest request,
            CancellationToken cancellationToken = default)
        {
            var erroresPrevios = new List<string>();
            erroresPrevios.AddRange(RegisterClienteValidator.ValidarIdentificacionPresente(request));
            if (erroresPrevios.Count > 0)
                return DataOperationResult<RegisterClienteResponse>.Fail("Validación", erroresPrevios);

            erroresPrevios.AddRange(RegisterClienteValidator.ValidarUsuario(request));
            var digitos = ClienteValidator.SoloDigitosIdentificacion(request.CliNumeroIdentificacion);
            var clienteExistente = await _uow.Clientes.ObtenerPorIdentificacionAsync(digitos);

            if (clienteExistente == null)
                erroresPrevios.AddRange(RegisterClienteValidator.ValidarDatosClienteNuevo(request));
            else if (!ClienteEstados.EsActivo(clienteExistente.CliEstado))
                erroresPrevios.Add("El cliente no puede registrarse en línea. Contacte soporte.");

            if (erroresPrevios.Count > 0)
                return DataOperationResult<RegisterClienteResponse>.Fail("Validación", erroresPrevios);

            var usernameTrim = request.Username.Trim();
            var correoNorm = request.Correo.Trim().ToLowerInvariant();

            if (await _uow.Usuarios.ObtenerPorUsernameIgnoreCaseAsync(usernameTrim) != null)
                return DataOperationResult<RegisterClienteResponse>.Fail(
                    "El nombre de usuario ya está en uso.",
                    new[] { "Elija otro nombre de usuario." });

            if (await _uow.Usuarios.ObtenerPorCorreoIgnoreCaseAsync(correoNorm) != null)
                return DataOperationResult<RegisterClienteResponse>.Fail(
                    "El correo ya está registrado.",
                    new[] { "Utilice otro correo o recupere su cuenta." });

            if (clienteExistente != null)
            {
                if (await _uow.Usuarios.ObtenerPorIdClienteAsync(clienteExistente.IdCliente) != null)
                {
                    return DataOperationResult<RegisterClienteResponse>.Fail(
                        "Este cliente ya tiene una cuenta registrada.",
                        new[] { "Inicie sesión o use recuperación de acceso." });
                }
            }
            else
            {
                var correoClienteNorm = string.IsNullOrWhiteSpace(request.CliCorreoElectronico)
                    ? correoNorm
                    : request.CliCorreoElectronico.Trim().ToLowerInvariant();

                if (await _uow.Clientes.ExisteCorreoElectronicoCualquierEstadoAsync(correoClienteNorm, null))
                {
                    return DataOperationResult<RegisterClienteResponse>.Fail(
                        "Ya existe un cliente con ese correo electrónico.",
                        new[] { "Verifique el correo del perfil o contacte soporte." });
                }
            }

            try
            {
                var payload = await _uow.ExecuteInTransactionAsync(async () =>
                {
                    var rol = await _uow.Roles.ObtenerActivoPorNombreNormalizadoAsync(RolesAplicacion.Cliente);
                    if (rol == null)
                        throw new InvalidOperationException("El rol CLIENTE no existe o no está activo en el sistema.");

                    var cli = await _uow.Clientes.ObtenerPorIdentificacionAsync(digitos);
                    int idCliente;

                    if (cli != null)
                    {
                        if (!ClienteEstados.EsActivo(cli.CliEstado))
                            throw new InvalidOperationException("El cliente no puede registrarse en línea. Contacte soporte.");

                        if (await _uow.Usuarios.ObtenerPorIdClienteAsync(cli.IdCliente) != null)
                            throw new InvalidOperationException("Este cliente ya tiene una cuenta registrada.");

                        idCliente = cli.IdCliente;
                    }
                    else
                    {
                        if (await _uow.Clientes.ExisteNumeroIdentificacionCualquierEstadoAsync(digitos, null))
                            throw new InvalidOperationException("Ya existe un registro con esa identificación.");

                        var correoClienteNorm = string.IsNullOrWhiteSpace(request.CliCorreoElectronico)
                            ? correoNorm
                            : request.CliCorreoElectronico.Trim().ToLowerInvariant();

                        if (await _uow.Clientes.ExisteCorreoElectronicoCualquierEstadoAsync(correoClienteNorm, null))
                            throw new InvalidOperationException("Ya existe un cliente con ese correo electrónico.");

                        var tipo = request.CliTipoIdentificacion.Trim().ToUpperInvariant();
                        var entidadCliente = new ClienteEntity
                        {
                            CliGuid = Guid.NewGuid(),
                            CliNombres = request.CliNombres!.Trim(),
                            CliApellidos = request.CliApellidos!.Trim(),
                            CliRazonSocial = string.IsNullOrWhiteSpace(request.CliRazonSocial)
                                ? null
                                : request.CliRazonSocial.Trim(),
                            CliTipoIdentificacion = tipo,
                            CliNumeroIdentificacion = digitos,
                            CliCorreoElectronico = correoClienteNorm,
                            CliTelefono = request.CliTelefono!.Trim(),
                            CliDireccion = string.IsNullOrWhiteSpace(request.CliDireccion)
                                ? null
                                : request.CliDireccion.Trim(),
                            CliEsPersonaJuridica = request.CliEsPersonaJuridica,
                            CliEstado = ClienteEstados.Activo,
                            CliEsEliminado = false,
                            CliFechaRegistroUtc = DateTime.UtcNow,
                            CliCreadoPorUsuario = "ECOMMERCE_REGISTER",
                            CliAccionUltima = "CREAR"
                        };

                        await _uow.Clientes.InsertarAsync(entidadCliente);
                        await _uow.SaveChangesAsync(cancellationToken);
                        idCliente = entidadCliente.IdCliente;
                    }

                    if (await _uow.Usuarios.ObtenerPorUsernameIgnoreCaseAsync(usernameTrim) != null)
                        throw new InvalidOperationException("El nombre de usuario ya está en uso.");
                    if (await _uow.Usuarios.ObtenerPorCorreoIgnoreCaseAsync(correoNorm) != null)
                        throw new InvalidOperationException("El correo ya está registrado.");

                    var hashed = _passwordHasherService.HashPassword(request.Password);
                    var usuario = new UsuarioAppEntity
                    {
                        UsuarioGuid = Guid.NewGuid(),
                        Username = usernameTrim,
                        Correo = correoNorm,
                        PasswordHash = hashed.PasswordHash,
                        PasswordSalt = hashed.PasswordSalt,
                        EstadoUsuario = UsuarioEstados.Activo,
                        EsEliminado = false,
                        Activo = true,
                        FechaRegistroUtc = DateTime.UtcNow,
                        CreadoPorUsuario = "ECOMMERCE_REGISTER",
                        IdCliente = idCliente
                    };

                    await _uow.Usuarios.InsertarAsync(usuario);
                    await _uow.SaveChangesAsync(cancellationToken);

                    var usuarioRol = new UsuarioRolEntity
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdRol = rol.IdRol,
                        EstadoUsuarioRol = UsuarioRolEstados.Activo,
                        EsEliminado = false,
                        Activo = true,
                        FechaRegistroUtc = DateTime.UtcNow,
                        CreadoPorUsuario = "ECOMMERCE_REGISTER"
                    };

                    await _uow.UsuariosRoles.InsertarAsync(usuarioRol);
                    await _uow.SaveChangesAsync(cancellationToken);

                    return new RegisterClienteResponse
                    {
                        IdUsuario = usuario.IdUsuario,
                        IdCliente = idCliente,
                        Username = usuario.Username,
                        Correo = usuario.Correo
                    };
                }, cancellationToken);

                var (token, expiration) = _tokenService.GenerateToken(
                    payload.IdUsuario,
                    payload.Username,
                    payload.Correo,
                    new[] { RolesAplicacion.Cliente });

                payload.Token = token;
                payload.ExpirationUtc = expiration;
                payload.Roles = new[] { RolesAplicacion.Cliente }.AsReadOnly();

                return DataOperationResult<RegisterClienteResponse>.Ok(payload, "Registro exitoso.");
            }
            catch (InvalidOperationException ex)
            {
                return DataOperationResult<RegisterClienteResponse>.Fail(
                    ex.Message,
                    new[] { ex.Message });
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sql &&
                                               (sql.Number == 2627 || sql.Number == 2601))
            {
                return DataOperationResult<RegisterClienteResponse>.Fail(
                    "No se pudo completar el registro por restricción de datos únicos.",
                    new[] { "Verifique usuario, correo o si el cliente ya tiene cuenta vinculada." });
            }
        }
    }
}
