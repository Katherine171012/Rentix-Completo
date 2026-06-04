using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class ReservaDataService : IReservaDataService
    {
        private readonly IUnitOfWork _uow;

        public ReservaDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<ReservaDataModel?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerPorIdAsync(idReserva);
            return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
        }

        public async Task<ReservaDataModel?> ObtenerPorGuidAsync(Guid guid, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerPorGuidAsync(guid);
            return entity is null ? null : ReservaDataMapper.ToDataModel(entity);
        }

        public async Task<List<ReservaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Reservas.ListarAsync();
            return entities.Select(ReservaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<ReservaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Reservas.ListarPorClienteAsync(idCliente);
            return entities.Select(ReservaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<ReservaDataModel>> ListarPorVehiculoAsync(int idVehiculo, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Reservas.ListarPorVehiculoAsync(idVehiculo);
            return entities.Select(ReservaDataMapper.ToDataModel).ToList();
        }

        public Task<bool> ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc, CancellationToken cancellationToken = default) =>
            _uow.Reservas.ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(idVehiculo, desdeUtc);

        public Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc, CancellationToken cancellationToken = default) =>
            _uow.Reservas.ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(idVehiculo, desdeUtc);

        public Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(int idCliente, DateTime desdeUtc, CancellationToken cancellationToken = default) =>
            _uow.Reservas.ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(idCliente, desdeUtc);

        public async Task<DataPagedResult<ReservaDataModel>> BuscarPaginadoAsync(ReservaFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            // Para reservas con múltiples filtros, combinamos listas del repositorio
            List<MicroservicioAutosDataAccess.Entities.ReservaEntity> base_list;

            if (filtro.IdCliente.HasValue)
                base_list = await _uow.Reservas.ListarPorClienteAsync(filtro.IdCliente.Value);
            else if (filtro.IdVehiculo.HasValue)
                base_list = await _uow.Reservas.ListarPorVehiculoAsync(filtro.IdVehiculo.Value);
            else
                // Fallback: listar por cliente 0 devuelve vacío; usar una reserva "todo" no está en el repo
                // Se devuelve vacío si no hay filtro de entidad específica
                base_list = await _uow.Reservas.ListarAsync();

            var query = base_list.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.Estado))
                query = query.Where(r => r.ResEstado == filtro.Estado);

            if (filtro.FechaDesde.HasValue)
                query = query.Where(r => r.ResFechaInicio >= filtro.FechaDesde.Value);

            if (filtro.FechaHasta.HasValue)
                query = query.Where(r => r.ResFechaFin <= filtro.FechaHasta.Value);

            if (!string.IsNullOrWhiteSpace(filtro.ResCreadoPorUsuario))
            {
                var u = filtro.ResCreadoPorUsuario.Trim();
                query = query.Where(r =>
                    r.ResCreadoPorUsuario != null &&
                    r.ResCreadoPorUsuario.Equals(u, StringComparison.OrdinalIgnoreCase));
            }

            var total = query.Count();
            var items = query
                .Skip((filtro.PageNumber - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .Select(ReservaDataMapper.ToDataModel)
                .ToList();

            return new DataPagedResult<ReservaDataModel>
            {
                Items = items,
                PageNumber = filtro.PageNumber,
                PageSize = filtro.PageSize,
                TotalRecords = total
            };
        }

        public async Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = ReservaDataMapper.ToEntity(model);
            await _uow.Reservas.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return ReservaDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerParaActualizarAsync(model.IdReserva)
                ?? throw new KeyNotFoundException($"Reserva {model.IdReserva} no encontrada.");

            entity.ResFechaInicio = model.ResFechaInicio;
            entity.ResFechaFin = model.ResFechaFin;
            entity.ResPrecioPorDia = model.ResPrecioPorDia;
            entity.ResSubtotal = model.ResSubtotal;
            entity.ResTotalExtra = model.ResTotalExtra;
            entity.ResTotal = model.ResTotal;
            entity.ResEstado = model.ResEstado;
            entity.ResObservacion = model.ResObservacion;
            entity.ResModificadoPorUsuario = model.ResModificadoPorUsuario;
            entity.ResFechaModificacionUtc = model.ResFechaModificacionUtc;
            entity.ResModificadoDesde = model.ResModificadoDesde;
            entity.ResAccionUltima = model.ResAccionUltima;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task CambiarEstadoAsync(int idReserva, string estado, string usuario, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva)
                ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");

            entity.ResEstado = estado;
            entity.ResModificadoPorUsuario = usuario;
            entity.ResFechaModificacionUtc = DateTime.UtcNow;
            entity.ResAccionUltima = "CAMBIO_ESTADO";

            if (ReservaEstados.EsReservaConfirmada(estado))
                entity.ResFechaConfirmacionUtc = DateTime.UtcNow;
            else if (string.Equals(estado, ReservaEstados.Cancelada, StringComparison.OrdinalIgnoreCase))
                entity.ResFechaCancelacionUtc = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva)
                ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");

            entity.ResEsEliminado = true;
            entity.ResFechaEliminacionUtc = DateTime.UtcNow;
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task<FacturaDataModel> ConfirmarReservaEmitirFacturaAsync(
            int idReserva,
            string usuario,
            decimal impuestoPorcentaje,
            CancellationToken cancellationToken = default)
        {
            var reserva = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva)
                ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");

            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"La reserva no está pendiente (estado {reserva.ResEstado}).");

            var previas = await _uow.Facturas.ListarPorReservaAsync(idReserva);
            if (previas.Count > 0)
                throw new InvalidOperationException("La reserva ya tiene una factura asociada (una factura por reserva).");

            var numero = await GenerarNumeroFacturaUnicoAsync(cancellationToken);
            var baseImponible = reserva.ResSubtotal + reserva.ResTotalExtra;
            var imp = Math.Round(baseImponible * (impuestoPorcentaje / 100m), 2, MidpointRounding.AwayFromZero);
            var totalFac = baseImponible + imp;

            var fac = new FacturaEntity
            {
                FacGuid = Guid.NewGuid(),
                FacIdReserva = idReserva,
                FacIdCliente = reserva.ResIdCliente,
                FacNumero = numero,
                FacFechaEmisionUtc = DateTime.UtcNow,
                FacSubtotal = baseImponible,
                FacImpuesto = imp,
                FacTotal = totalFac,
                FacEstado = FacturaEstados.Activa,
                FacEsEliminado = false,
                FacFechaRegistroUtc = DateTime.UtcNow,
                FacCreadoPorUsuario = usuario
            };

            await _uow.Facturas.InsertarAsync(fac);

            reserva.ResEstado = ReservaEstados.Confirmada;
            reserva.ResFechaConfirmacionUtc = DateTime.UtcNow;
            reserva.ResModificadoPorUsuario = usuario;
            reserva.ResFechaModificacionUtc = DateTime.UtcNow;
            reserva.ResAccionUltima = "CONFIRMAR";

            await _uow.SaveChangesAsync(cancellationToken);
            return FacturaDataMapper.ToDataModel(fac);
        }

        public async Task CancelarReservaConFacturaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
        {
            var reserva = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva)
                ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");

            if (string.Equals(reserva.ResEstado, ReservaEstados.Cancelada, StringComparison.OrdinalIgnoreCase))
                return;

            if (string.Equals(reserva.ResEstado, ReservaEstados.Inactiva, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La reserva está inactiva.");

            var facturas = await _uow.Facturas.ListarPorReservaAsync(idReserva);
            foreach (var fv in facturas.Where(f => FacturaEstados.EsFacturaOperativa(f.FacEstado)))
            {
                var fe = await _uow.Facturas.ObtenerParaActualizarAsync(fv.IdFactura)
                    ?? throw new InvalidOperationException($"Factura {fv.IdFactura} no encontrada para actualizar.");
                fe.FacEstado = FacturaEstados.Cancelada;
                fe.FacModificadoPorUsuario = usuario;
                fe.FacFechaModificacionUtc = DateTime.UtcNow;
                fe.FacAccionUltima = "CANCELAR_RESERVA";
            }

            reserva.ResEstado = ReservaEstados.Cancelada;
            reserva.ResFechaCancelacionUtc = DateTime.UtcNow;
            reserva.ResModificadoPorUsuario = usuario;
            reserva.ResFechaModificacionUtc = DateTime.UtcNow;
            reserva.ResAccionUltima = "CANCELAR";

            // Al cancelar una reserva se liberan sus asignaciones de conductores.
            await _uow.ReservasConductores.EliminarPorReservaAsync(idReserva);

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarMontosReservaAsync(
            int idReserva,
            decimal subtotal,
            decimal totalExtra,
            decimal total,
            string? usuario,
            CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva)
                ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");

            entity.ResSubtotal = subtotal;
            entity.ResTotalExtra = totalExtra;
            entity.ResTotal = total;
            entity.ResModificadoPorUsuario = usuario;
            entity.ResFechaModificacionUtc = DateTime.UtcNow;
            entity.ResAccionUltima = "RECALC_MONTO";

            await _uow.SaveChangesAsync(cancellationToken);
        }

        private async Task<string> GenerarNumeroFacturaUnicoAsync(CancellationToken cancellationToken)
        {
            var all = await _uow.Facturas.ListarAsync();
            var max = 0;
            foreach (var f in all)
            {
                var n = f.FacNumero?.Trim() ?? string.Empty;
                if (!n.StartsWith("FAC-", StringComparison.OrdinalIgnoreCase)) continue;
                var part = n.Substring(4);
                if (int.TryParse(part, out var value) && value > max) max = value;
            }

            for (var i = max + 1; i < max + 1000; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var candidate = $"FAC-{i:D8}";
                if (!await _uow.Facturas.ExisteNumeroFacturaAsync(candidate))
                    return candidate;
            }

            throw new InvalidOperationException("No se pudo generar un número secuencial FAC.");
        }
    }
}
