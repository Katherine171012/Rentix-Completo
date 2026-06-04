using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ClienteDataService : IClienteDataService
    {
        private readonly IUnitOfWork _uow;

        public ClienteDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ClienteDataModel?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Clientes.ObtenerPorIdAsync(idCliente);
            return entity is null ? null : ClienteDataMapper.ToDataModel(entity);
        }

        public async Task<ClienteDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Clientes.ObtenerPorIdentificacionAsync(numeroIdentificacion);
            return entity is null ? null : ClienteDataMapper.ToDataModel(entity);
        }

        public Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default) =>
            _uow.Clientes.ExisteNumeroIdentificacionCualquierEstadoAsync(numeroIdentificacion, excludeIdCliente);

        public Task<bool> ExisteCorreoElectronicoCualquierEstadoAsync(string correoElectronico, int? excludeIdCliente, CancellationToken cancellationToken = default) =>
            _uow.Clientes.ExisteCorreoElectronicoCualquierEstadoAsync(correoElectronico, excludeIdCliente);

        public async Task<List<ClienteDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = true, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Clientes.ListarAsync(soloActivos, inactivosAlFinal);
            return entities.Select(ClienteDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<ClienteDataModel>> BuscarPaginadoAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Clientes.ListarAsync(filtro.SoloActivos, filtro.InactivosAlFinal);
            var query = todos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Parametro))
            {
                var p = filtro.Parametro.Trim();
                query = query.Where(c =>
                    c.CliNombres.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    c.CliApellidos.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    (c.CliRazonSocial != null && c.CliRazonSocial.Contains(p, StringComparison.OrdinalIgnoreCase)) ||
                    c.CliNumeroIdentificacion.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    c.CliCorreoElectronico.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    c.CliTelefono.Contains(p, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Nombres))
                query = query.Where(c => c.CliNombres.Contains(filtro.Nombres, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.Apellidos))
                query = query.Where(c => c.CliApellidos.Contains(filtro.Apellidos, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.NumeroIdentificacion))
                query = query.Where(c => c.CliNumeroIdentificacion.Contains(filtro.NumeroIdentificacion, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.CorreoElectronico))
                query = query.Where(c => c.CliCorreoElectronico.Contains(filtro.CorreoElectronico, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.Estado))
                query = query.Where(c => c.CliEstado == filtro.Estado);

            if (filtro.EsPersonaJuridica.HasValue)
                query = query.Where(c => c.CliEsPersonaJuridica == filtro.EsPersonaJuridica.Value);

            if (filtro.InactivosAlFinal && !filtro.SoloActivos)
                query = query.OrderBy(c => ClienteEstados.EsActivo(c.CliEstado) ? 0 : 1)
                    .ThenBy(c => c.CliApellidos)
                    .ThenBy(c => c.CliNombres);
            else
                query = query.OrderBy(c => c.CliApellidos).ThenBy(c => c.CliNombres);

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(ClienteDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<ClienteDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = ClienteDataMapper.ToEntity(model);
            await _uow.Clientes.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ClienteDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Clientes.ObtenerParaActualizarAsync(model.IdCliente)
                ?? throw new KeyNotFoundException($"Cliente {model.IdCliente} no encontrado.");

            // Identificación no se modifica por API (tipo y número quedan fijos).
            entity.CliNombres = model.CliNombres;
            entity.CliApellidos = model.CliApellidos;
            entity.CliRazonSocial = model.CliRazonSocial;
            entity.CliCorreoElectronico = model.CliCorreoElectronico;
            entity.CliTelefono = model.CliTelefono;
            entity.CliDireccion = model.CliDireccion;
            // Tipo de persona e identificación no se alteran por esta API.
            entity.CliEstado = model.CliEstado;
            entity.CliModificadoPorUsuario = model.CliModificadoPorUsuario;
            entity.CliFechaModificacionUtc = DateTime.UtcNow;
            entity.CliModificadoDesde = model.CliModificadoDesde;
            entity.CliAccionUltima = string.IsNullOrWhiteSpace(model.CliAccionUltima) ? "ACTUALIZAR" : model.CliAccionUltima;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task InactivarAsync(int idCliente, string usuarioEjecutor, CancellationToken cancellationToken = default)
        {
            await _uow.Clientes.EliminarAsync(idCliente, usuarioEjecutor);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
