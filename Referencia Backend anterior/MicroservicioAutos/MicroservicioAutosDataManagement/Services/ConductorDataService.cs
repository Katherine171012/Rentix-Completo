using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ConductorDataService : IConductorDataService
    {
        private readonly IUnitOfWork _uow;

        public ConductorDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ConductorDataModel?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Conductores.ObtenerPorIdAsync(idConductor);
            return entity is null ? null : ConductorDataMapper.ToDataModel(entity);
        }

        public async Task<ConductorDataModel?> ObtenerPorLicenciaAsync(string numeroLicencia, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Conductores.ObtenerPorLicenciaAsync(numeroLicencia.Trim());
            return entity is null ? null : ConductorDataMapper.ToDataModel(entity);
        }

        public async Task<ConductorDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Conductores.ObtenerPorIdentificacionAsync(numeroIdentificacion.Trim());
            return entity is null ? null : ConductorDataMapper.ToDataModel(entity);
        }

        public Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor, CancellationToken cancellationToken = default) =>
            _uow.Conductores.ExisteNumeroIdentificacionCualquierEstadoAsync(numeroIdentificacion, excludeIdConductor);

        public Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor, CancellationToken cancellationToken = default) =>
            _uow.Conductores.ExisteNumeroLicenciaCualquierEstadoAsync(numeroLicencia, excludeIdConductor);

        public async Task<List<ConductorDataModel>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Conductores.ListarAsync(soloActivos, inactivosAlFinal);
            return entities.Select(ConductorDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<ConductorDataModel>> BuscarPaginadoAsync(ConductorFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Conductores.ListarAsync(filtro.SoloActivos, filtro.InactivosAlFinal);
            var query = todos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Parametro))
            {
                var p = filtro.Parametro.Trim();
                query = query.Where(c =>
                    c.ConNombre1.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    (c.ConNombre2 != null && c.ConNombre2.Contains(p, StringComparison.OrdinalIgnoreCase)) ||
                    c.ConApellido1.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    (c.ConApellido2 != null && c.ConApellido2.Contains(p, StringComparison.OrdinalIgnoreCase)) ||
                    c.NumeroIdentificacion.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    c.NumeroLicencia.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    c.ConCorreo.Contains(p, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtro.Nombre))
                query = query.Where(c =>
                    c.ConNombre1.Contains(filtro.Nombre, StringComparison.OrdinalIgnoreCase) ||
                    c.ConApellido1.Contains(filtro.Nombre, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.TipoIdentificacion))
                query = query.Where(c => c.TipoIdentificacion == filtro.TipoIdentificacion);

            if (!string.IsNullOrWhiteSpace(filtro.NumeroIdentificacion))
                query = query.Where(c => c.NumeroIdentificacion.Contains(filtro.NumeroIdentificacion, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.NumeroLicencia))
                query = query.Where(c => c.NumeroLicencia.Contains(filtro.NumeroLicencia, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.EstadoConductor))
                query = query.Where(c => c.EstadoConductor == filtro.EstadoConductor);

            if (filtro.InactivosAlFinal && !filtro.SoloActivos)
                query = query.OrderBy(c => c.EstadoConductor == CatalogoEstados.Inactivo ? 1 : 0)
                    .ThenBy(c => c.ConApellido1)
                    .ThenBy(c => c.ConNombre1);
            else
                query = query.OrderBy(c => c.ConApellido1).ThenBy(c => c.ConNombre1);

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(ConductorDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<ConductorDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<ConductorDataModel> CrearAsync(ConductorDataModel model, CancellationToken cancellationToken = default)
        {
            model.ConductorGuid = model.ConductorGuid == default ? Guid.NewGuid() : model.ConductorGuid;
            model.TipoIdentificacion = model.TipoIdentificacion.Trim();
            model.NumeroIdentificacion = model.NumeroIdentificacion.Trim().ToUpperInvariant();
            model.NumeroLicencia = model.NumeroLicencia.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(model.CodigoConductor))
                model.CodigoConductor = await GenerarCodigoConductorUnicoAsync(cancellationToken);

            model.EstadoConductor = CatalogoEstados.Activo;
            model.EsEliminado = false;
            model.FechaRegistroUtc = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var entity = ConductorDataMapper.ToEntity(model);
            await _uow.Conductores.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ConductorDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(ConductorDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Conductores.ObtenerParaActualizarAsync(model.IdConductor)
                ?? throw new KeyNotFoundException($"Conductor {model.IdConductor} no encontrado.");

            // Documento de identidad y código interno no se modifican por API.
            entity.ConNombre1 = model.ConNombre1;
            entity.ConNombre2 = model.ConNombre2;
            entity.ConApellido1 = model.ConApellido1;
            entity.ConApellido2 = model.ConApellido2;
            entity.NumeroLicencia = model.NumeroLicencia.Trim().ToUpperInvariant();
            entity.FechaVencimientoLicencia = model.FechaVencimientoLicencia;
            entity.EdadConductor = model.EdadConductor;
            entity.ConTelefono = model.ConTelefono;
            entity.ConCorreo = model.ConCorreo;
            entity.EstadoConductor = model.EstadoConductor;
            entity.ModificadoPorUsuario = model.ModificadoPorUsuario;
            entity.FechaModificacionUtc = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idConductor, CancellationToken cancellationToken = default)
        {
            await _uow.Conductores.EliminarAsync(idConductor);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        private async Task<string> GenerarCodigoConductorUnicoAsync(CancellationToken cancellationToken)
        {
            for (var i = 0; i < 25; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var codigo = "C" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
                if (!await _uow.Conductores.ExisteCodigoConductorCualquierEstadoAsync(codigo))
                    return codigo;
            }

            throw new InvalidOperationException("No se pudo generar un código único de conductor.");
        }
    }
}
