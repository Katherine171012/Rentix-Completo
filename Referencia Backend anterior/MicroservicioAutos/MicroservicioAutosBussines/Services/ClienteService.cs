using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Cliente;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteDataService _clienteDataService;
        private readonly IReservaDataService _reservaDataService;
        private readonly IUsuarioDataService _usuarioDataService;

        public ClienteService(
            IClienteDataService clienteDataService,
            IReservaDataService reservaDataService,
            IUsuarioDataService usuarioDataService)
        {
            _clienteDataService = clienteDataService;
            _reservaDataService = reservaDataService;
            _usuarioDataService = usuarioDataService;
        }

        public async Task<ClienteResponse> CrearClienteAsync(CrearClienteRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ClienteValidator.ValidarCreacion(request);
            if (errors.Count > 0)
                throw new ValidationException("Error al crear cliente", errors);

            var tipo = request.CliTipoIdentificacion.Trim().ToUpperInvariant();
            var digitos = ClienteValidator.SoloDigitosIdentificacion(request.CliNumeroIdentificacion);

            if (await _clienteDataService.ExisteNumeroIdentificacionCualquierEstadoAsync(digitos, null, cancellationToken))
                throw new ConflictException($"Ya existe un cliente con la identificación {digitos}.");

            var correoNorm = request.CliCorreoElectronico.Trim().ToLowerInvariant();
            if (await _clienteDataService.ExisteCorreoElectronicoCualquierEstadoAsync(correoNorm, null, cancellationToken))
                throw new ConflictException($"Ya existe un cliente con el correo {correoNorm}.");

            var dataModel = request.ToDataModel();
            dataModel.CliTipoIdentificacion = tipo;
            dataModel.CliNumeroIdentificacion = digitos;
            dataModel.CliCorreoElectronico = correoNorm;
            dataModel.CliTelefono = request.CliTelefono.Trim();

            var result = await _clienteDataService.CrearAsync(dataModel, cancellationToken);
            return result.ToResponse();
        }

        public async Task<ClienteResponse> ActualizarClienteAsync(ActualizarClienteRequest request, CancellationToken cancellationToken = default)
        {
            request.CliEstado = ClienteEstados.Normalizar(request.CliEstado);

            var cliente = await _clienteDataService.ObtenerPorIdAsync(request.IdCliente, cancellationToken);
            if (cliente == null)
                throw new NotFoundException($"Cliente con ID {request.IdCliente} no encontrado.");

            var errors = ClienteValidator.ValidarActualizacion(request, cliente.CliEsPersonaJuridica);
            if (errors.Count > 0)
                throw new ValidationException("Error al actualizar cliente", errors);

            var advertencias = new List<string>();
            if (await _reservaDataService.ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(
                    request.IdCliente, System.DateTime.UtcNow, cancellationToken))
            {
                advertencias.Add(
                    "El cliente tiene reserva(s) pendiente(s) o confirmada(s) vigentes o futuras; verifique antes de cambios sensibles.");
            }

            var model = request.ToDataModel();
            var correoNorm = request.CliCorreoElectronico.Trim().ToLowerInvariant();
            if (await _clienteDataService.ExisteCorreoElectronicoCualquierEstadoAsync(correoNorm, request.IdCliente, cancellationToken))
                throw new ConflictException($"Ya existe otro cliente con el correo {correoNorm}.");

            model.CliCorreoElectronico = correoNorm;
            model.CliTelefono = request.CliTelefono.Trim();

            await _clienteDataService.ActualizarAsync(model, cancellationToken);

            var actualizado = await _clienteDataService.ObtenerPorIdAsync(request.IdCliente, cancellationToken)
                ?? throw new NotFoundException($"Cliente con ID {request.IdCliente} no encontrado.");
            return actualizado.ToResponse(advertencias);
        }

        public async Task<ClienteResponse?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default)
        {
            var result = await _clienteDataService.ObtenerPorIdAsync(idCliente, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<ClienteResponse?> ObtenerPorIdentificacionAsync(string identificacion, CancellationToken cancellationToken = default)
        {
            var digitos = ClienteValidator.SoloDigitosIdentificacion(identificacion);
            var result = await _clienteDataService.ObtenerPorIdentificacionAsync(digitos, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<ClienteResponse?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            var usuario = await _usuarioDataService.ObtenerPorUsernameIgnoreCaseAsync(username, cancellationToken);
            if (usuario?.IdCliente == null)
                return null;

            var cliente = await _clienteDataService.ObtenerPorIdAsync(usuario.IdCliente.Value, cancellationToken);
            return cliente?.ToResponse();
        }

        public async Task<IEnumerable<ClienteResponse>> ListarClientesAsync(
            bool soloActivos = false,
            bool inactivosAlFinal = true,
            CancellationToken cancellationToken = default)
        {
            var results = await _clienteDataService.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<BusinessPagedResult<ClienteResponse>> BuscarClientesPaginadoAsync(ClienteFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _clienteDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            return new BusinessPagedResult<ClienteResponse>
            {
                Items = pagedResult.Items.Select(x => x.ToResponse()).ToList(),
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<OperationResult> InactivarClienteAsync(
            int idCliente,
            string usuarioEjecutor,
            bool forzar = false,
            CancellationToken cancellationToken = default)
        {
            var cliente = await _clienteDataService.ObtenerPorIdAsync(idCliente, cancellationToken);
            if (cliente == null)
                throw new NotFoundException($"Cliente con ID {idCliente} no encontrado.");

            if (!ClienteEstados.EsActivo(cliente.CliEstado) || cliente.CliEsEliminado)
                return OperationResult.Fail("El cliente ya está inactivo.");

            if (!forzar &&
                await _reservaDataService.ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(idCliente, System.DateTime.UtcNow, cancellationToken))
            {
                return OperationResult.Fail(
                    "El cliente tiene reserva(s) pendiente(s) o confirmada(s) vigentes o futuras. Use forzar=true para inactivarlo.");
            }

            var usuario = string.IsNullOrWhiteSpace(usuarioEjecutor) ? "sistema" : usuarioEjecutor.Trim();
            try
            {
                await _clienteDataService.InactivarAsync(idCliente, usuario, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                return OperationResult.Fail($"No se pudo inactivar el cliente de forma segura: {ex.Message}");
            }

            return OperationResult.Ok("Cliente inactivado correctamente.");
        }
    }
}
