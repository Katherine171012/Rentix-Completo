using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ReservaRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<ReservaEntity?> ObtenerPorIdAsync(int idReserva)
        {
            return await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .Include(r => r.Vehiculo)
                    .ThenInclude(v => v.Categoria)
                .FirstOrDefaultAsync(r => r.IdReserva == idReserva);
        }

        public async Task<ReservaEntity?> ObtenerPorGuidAsync(Guid guid)
        {
            return await _context.Reservas
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.ResGuid == guid);
        }

        public async Task<List<ReservaEntity>> ListarAsync()
        {
            return await _context.Reservas
                .AsNoTracking()
                .Include(r => r.Cliente)
                .Include(r => r.Vehiculo)
                .OrderByDescending(r => r.ResFechaRegistroUtc)
                .ToListAsync();
        }

        public async Task<List<ReservaEntity>> ListarPorClienteAsync(int idCliente)
        {
            return await _context.Reservas
                .AsNoTracking()
                .Where(r => r.ResIdCliente == idCliente)
                .OrderByDescending(r => r.ResFechaRegistroUtc)
                .ToListAsync();
        }

        public async Task<List<ReservaEntity>> ListarPorVehiculoAsync(int idVehiculo)
        {
            return await _context.Reservas
                .AsNoTracking()
                .Where(r => r.ResIdVehiculo == idVehiculo)
                .OrderByDescending(r => r.ResFechaRegistroUtc)
                .ToListAsync();
        }

        public async Task<bool> ExisteReservaConfirmadaVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.ResIdVehiculo == idVehiculo &&
                !r.ResEsEliminado &&
                (r.ResEstado == ReservaEstados.Confirmada || r.ResEstado == ReservaEstados.ConfirmadaLegacy) &&
                r.ResFechaFin >= desdeUtc);
        }

        public async Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorVehiculoAsync(int idVehiculo, DateTime desdeUtc)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.ResIdVehiculo == idVehiculo &&
                !r.ResEsEliminado &&
                (r.ResEstado == ReservaEstados.Pendiente ||
                 r.ResEstado == ReservaEstados.Confirmada ||
                 r.ResEstado == ReservaEstados.ConfirmadaLegacy) &&
                r.ResFechaFin >= desdeUtc);
        }

        public async Task<bool> ExisteReservaQueBloqueaCalendarioVigenteOFuturaPorClienteAsync(int idCliente, DateTime desdeUtc)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.ResIdCliente == idCliente &&
                !r.ResEsEliminado &&
                (r.ResEstado == ReservaEstados.Pendiente ||
                 r.ResEstado == ReservaEstados.Confirmada ||
                 r.ResEstado == ReservaEstados.ConfirmadaLegacy) &&
                r.ResFechaFin >= desdeUtc);
        }

        public async Task<bool> ExisteOtraReservaBloqueanteAsync(int idVehiculo, int excluirIdReserva)
        {
            return await _context.Reservas.AnyAsync(r =>
                r.IdReserva != excluirIdReserva &&
                r.ResIdVehiculo == idVehiculo &&
                !r.ResEsEliminado &&
                (r.ResEstado == ReservaEstados.Pendiente ||
                 r.ResEstado == ReservaEstados.Confirmada ||
                 r.ResEstado == ReservaEstados.ConfirmadaLegacy));
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<ReservaEntity?> ObtenerParaActualizarAsync(int idReserva)
        {
            return await _context.Reservas
                .FirstOrDefaultAsync(r => r.IdReserva == idReserva);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(ReservaEntity reserva)
        {
            await _context.Reservas.AddAsync(reserva);
        }

        public async Task EliminarAsync(int idReserva)
        {
            var reserva = await _context.Reservas
                .FirstOrDefaultAsync(r => r.IdReserva == idReserva);

            if (reserva == null) return;

            reserva.ResEsEliminado = true;
            reserva.ResEstado = ReservaEstados.Inactiva;
            reserva.ResFechaEliminacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
