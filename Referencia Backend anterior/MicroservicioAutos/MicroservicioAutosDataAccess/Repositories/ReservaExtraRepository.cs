using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ReservaExtraRepository : IReservaExtraRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ReservaExtraRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<ReservaExtraEntity?> ObtenerPorIdAsync(int idReservaXExtra)
        {
            return await _context.ReservasExtras
                .AsNoTracking()
                .Include(r => r.Extra)
                .FirstOrDefaultAsync(r => r.IdReservaXExtra == idReservaXExtra);
        }

        public async Task<List<ReservaExtraEntity>> ListarPorReservaAsync(int idReserva)
        {
            return await _context.ReservasExtras
                .AsNoTracking()
                .Include(r => r.Extra)
                .Where(r => r.RxeIdReserva == idReserva)
                .ToListAsync();
        }

        public async Task InsertarAsync(ReservaExtraEntity reservaExtra)
        {
            await _context.ReservasExtras.AddAsync(reservaExtra);
        }

        public async Task EliminarAsync(int idReservaXExtra)
        {
            var extra = await _context.ReservasExtras
                .FirstOrDefaultAsync(r => r.IdReservaXExtra == idReservaXExtra);

            if (extra == null) return;

            _context.ReservasExtras.Remove(extra);
        }

        public async Task EliminarPorReservaAsync(int idReserva)
        {
            var extras = await _context.ReservasExtras
                .Where(r => r.RxeIdReserva == idReserva)
                .ToListAsync();

            _context.ReservasExtras.RemoveRange(extras);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
