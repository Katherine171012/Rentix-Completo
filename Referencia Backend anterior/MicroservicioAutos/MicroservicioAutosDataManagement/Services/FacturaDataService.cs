using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class FacturaDataService : IFacturaDataService
    {
        private readonly IUnitOfWork _uow;

        public FacturaDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<FacturaDataModel?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Facturas.ObtenerPorIdAsync(idFactura);
            return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
        }

        public async Task<FacturaDataModel?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Facturas.ObtenerPorNumeroAsync(numero);
            return entity is null ? null : FacturaDataMapper.ToDataModel(entity);
        }

        public async Task<List<FacturaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Facturas.ListarAsync();
            return entities.Select(FacturaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<FacturaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Facturas.ListarPorClienteAsync(idCliente);
            return entities.Select(FacturaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<FacturaDataModel>> ListarPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Facturas.ListarPorReservaAsync(idReserva);
            return entities.Select(FacturaDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<FacturaDataModel>> BuscarPaginadoAsync(FacturaFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Facturas.ListarAsync();
            var query = todos.AsQueryable();

            if (filtro.FacIdCliente.HasValue)
                query = query.Where(f => f.FacIdCliente == filtro.FacIdCliente.Value);

            if (!string.IsNullOrWhiteSpace(filtro.FacNumero))
                query = query.Where(f => f.FacNumero.Contains(filtro.FacNumero, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(filtro.FacEstado))
                query = query.Where(f => f.FacEstado == filtro.FacEstado);

            if (filtro.FacIdReserva.HasValue)
                query = query.Where(f => f.FacIdReserva == filtro.FacIdReserva.Value);

            if (filtro.FacFechaDesde.HasValue)
                query = query.Where(f => f.FacFechaEmisionUtc >= filtro.FacFechaDesde.Value);

            if (filtro.FacFechaHasta.HasValue)
                query = query.Where(f => f.FacFechaEmisionUtc <= filtro.FacFechaHasta.Value);

            if (!string.IsNullOrWhiteSpace(filtro.FacCreadoPorUsuario))
            {
                var vendedor = filtro.FacCreadoPorUsuario.Trim();
                query = query.Where(f =>
                    f.FacCreadoPorUsuario != null &&
                    f.FacCreadoPorUsuario.Equals(vendedor, StringComparison.OrdinalIgnoreCase));
            }

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(FacturaDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<FacturaDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = FacturaDataMapper.ToEntity(model);
            await _uow.Facturas.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return FacturaDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Facturas.ObtenerParaActualizarAsync(model.IdFactura)
                ?? throw new KeyNotFoundException($"Factura {model.IdFactura} no encontrada.");

            entity.FacEstado = model.FacEstado;
            entity.FacSubtotal = model.FacSubtotal;
            entity.FacImpuesto = model.FacImpuesto;
            entity.FacTotal = model.FacTotal;
            entity.FacModificadoPorUsuario = model.FacModificadoPorUsuario;
            entity.FacFechaModificacionUtc = model.FacFechaModificacionUtc;
            entity.FacModificadoDesde = model.FacModificadoDesde;
            entity.FacAccionUltima = model.FacAccionUltima;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task CambiarEstadoAsync(int idFactura, string estado, string? modificadoPorUsuario, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Facturas.ObtenerParaActualizarAsync(idFactura)
                ?? throw new KeyNotFoundException($"Factura {idFactura} no encontrada.");

            entity.FacEstado = estado;
            entity.FacModificadoPorUsuario = modificadoPorUsuario;
            entity.FacFechaModificacionUtc = DateTime.UtcNow;
            entity.FacAccionUltima = "CAMBIO_ESTADO";

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idFactura, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Facturas.ObtenerParaActualizarAsync(idFactura)
                ?? throw new KeyNotFoundException($"Factura {idFactura} no encontrada.");

            entity.FacEsEliminado = true;
            entity.FacFechaEliminacionUtc = DateTime.UtcNow;
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
