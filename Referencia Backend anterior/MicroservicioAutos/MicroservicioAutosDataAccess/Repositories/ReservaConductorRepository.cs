using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ReservaConductorRepository : IReservaConductorRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ReservaConductorRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<ReservaConductorEntity?> ObtenerPorIdAsync(int idReservaXConductor)
        {
            return await _context.ReservasConductores
                .AsNoTracking()
                .Include(r => r.Conductor)
                .FirstOrDefaultAsync(r => r.IdReservaXConductor == idReservaXConductor);
        }

        public async Task<List<ReservaConductorEntity>> ListarPorReservaAsync(int idReserva)
        {
            return await _context.ReservasConductores
                .AsNoTracking()
                .Include(r => r.Conductor)
                .Where(r => r.RxcIdReserva == idReserva)
                .ToListAsync();
        }

        public async Task<ReservaConductorEntity?> ObtenerConductorPrincipalAsync(int idReserva)
        {
            return await _context.ReservasConductores
                .AsNoTracking()
                .Include(r => r.Conductor)
                .FirstOrDefaultAsync(r => r.RxcIdReserva == idReserva && r.RxcEsPrincipal);
        }

        public async Task QuitarMarcaPrincipalEnReservaAsync(int idReserva)
        {
            var items = await _context.ReservasConductores
                .Where(r => r.RxcIdReserva == idReserva && r.RxcEsPrincipal)
                .ToListAsync();
            foreach (var r in items)
                r.RxcEsPrincipal = false;
        }

        public async Task InsertarAsync(ReservaConductorEntity reservaConductor)
        {
            await _context.ReservasConductores.AddAsync(reservaConductor);
        }

        public async Task EliminarAsync(int idReservaXConductor)
        {
            var conductor = await _context.ReservasConductores
                .FirstOrDefaultAsync(r => r.IdReservaXConductor == idReservaXConductor);

            if (conductor == null) return;

            _context.ReservasConductores.Remove(conductor);
        }

        public async Task EliminarPorReservaAsync(int idReserva)
        {
            var conductores = await _context.ReservasConductores
                .Where(r => r.RxcIdReserva == idReserva)
                .ToListAsync();

            _context.ReservasConductores.RemoveRange(conductores);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
