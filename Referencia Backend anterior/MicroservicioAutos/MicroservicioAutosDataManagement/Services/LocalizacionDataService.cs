using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class LocalizacionDataService : ILocalizacionDataService
    {
        private readonly IUnitOfWork _uow;

        public LocalizacionDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<LocalizacionDataModel?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Localizaciones.ObtenerPorIdAsync(idLocalizacion);
            return entity is null ? null : LocalizacionDataMapper.ToDataModel(entity);
        }

        public async Task<LocalizacionDataModel?> ObtenerPorCodigoAsync(string codigoLocalizacion, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Localizaciones.ObtenerPorCodigoAsync(codigoLocalizacion);
            return entity is null ? null : LocalizacionDataMapper.ToDataModel(entity);
        }

        public async Task<List<LocalizacionDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Localizaciones.ListarAsync(soloActivos);
            return entities.Select(LocalizacionDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<LocalizacionDataModel>> BuscarPaginadoAsync(LocalizacionFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Localizaciones.ListarAsync(filtro.SoloActivos);
            var query = todos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Parametro))
            {
                var p = filtro.Parametro.Trim();
                query = query.Where(l =>
                    l.NombreLocalizacion.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    l.CodigoLocalizacion.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                    l.DireccionLocalizacion.Contains(p, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(filtro.NombreLocalizacion))
                query = query.Where(l => l.NombreLocalizacion.Contains(filtro.NombreLocalizacion, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.CodigoLocalizacion))
                query = query.Where(l => l.CodigoLocalizacion.Contains(filtro.CodigoLocalizacion, StringComparison.OrdinalIgnoreCase));

            if (filtro.IdCiudad.HasValue)
                query = query.Where(l => l.IdCiudad == filtro.IdCiudad.Value);

            if (!string.IsNullOrWhiteSpace(filtro.EstadoLocalizacion))
                query = query.Where(l => l.EstadoLocalizacion == filtro.EstadoLocalizacion);

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(LocalizacionDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<LocalizacionDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public Task<int> ContarVehiculosOperativosPorLocalizacionAsync(int idLocalizacion, CancellationToken cancellationToken = default) =>
            _uow.Vehiculos.ContarOperativosPorLocalizacionAsync(idLocalizacion);

        public async Task<LocalizacionDataModel> CrearAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default)
        {
            model.LocalizacionGuid = model.LocalizacionGuid == default ? Guid.NewGuid() : model.LocalizacionGuid;

            if (string.IsNullOrWhiteSpace(model.CodigoLocalizacion))
                model.CodigoLocalizacion = await GenerarCodigoLocalizacionUnicoAsync(cancellationToken);

            model.EstadoLocalizacion = CatalogoEstados.Activo;
            model.EsEliminado = false;
            model.FechaRegistroUtc = DateTime.UtcNow;
            if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
                model.OrigenRegistro = "API";

            var entity = LocalizacionDataMapper.ToEntity(model);
            await _uow.Localizaciones.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return LocalizacionDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Localizaciones.ObtenerParaActualizarAsync(model.IdLocalizacion)
                ?? throw new KeyNotFoundException($"Localizacion {model.IdLocalizacion} no encontrada.");

            entity.NombreLocalizacion = model.NombreLocalizacion;
            entity.IdCiudad = model.IdCiudad;
            entity.DireccionLocalizacion = model.DireccionLocalizacion;
            entity.TelefonoContacto = model.TelefonoContacto;
            entity.CorreoContacto = model.CorreoContacto;
            entity.HorarioAtencion = model.HorarioAtencion;
            entity.ZonaHoraria = model.ZonaHoraria;
            entity.EstadoLocalizacion = model.EstadoLocalizacion;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idLocalizacion, CancellationToken cancellationToken = default)
        {
            await _uow.Localizaciones.EliminarAsync(idLocalizacion);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        private async Task<string> GenerarCodigoLocalizacionUnicoAsync(CancellationToken cancellationToken)
        {
            for (var i = 0; i < 25; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var codigo = "L" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
                if (!await _uow.Localizaciones.ExisteCodigoCualquierEstadoAsync(codigo))
                    return codigo;
            }

            throw new InvalidOperationException("No se pudo generar un código único de localización.");
        }
    }
}
