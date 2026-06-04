using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class FacturaRepository : IFacturaRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public FacturaRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<FacturaEntity?> ObtenerPorIdAsync(int idFactura)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Cliente)
                .Include(f => f.Reserva)
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);
        }

        public async Task<FacturaEntity?> ObtenerPorNumeroAsync(string numero)
        {
            return await _context.Facturas
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FacNumero == numero);
        }

        public async Task<bool> ExisteNumeroFacturaAsync(string numero)
        {
            return await _context.Facturas.AnyAsync(f => f.FacNumero == numero);
        }

        public async Task<List<FacturaEntity>> ListarAsync()
        {
            return await _context.Facturas
                .AsNoTracking()
                .Include(f => f.Cliente)
                .Include(f => f.Reserva)
                .OrderByDescending(f => f.FacFechaEmisionUtc)
                .ToListAsync();
        }

        public async Task<List<FacturaEntity>> ListarPorClienteAsync(int idCliente)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(f => f.FacIdCliente == idCliente)
                .OrderByDescending(f => f.FacFechaEmisionUtc)
                .ToListAsync();
        }

        public async Task<List<FacturaEntity>> ListarPorReservaAsync(int idReserva)
        {
            return await _context.Facturas
                .AsNoTracking()
                .Where(f => f.FacIdReserva == idReserva)
                .ToListAsync();
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<FacturaEntity?> ObtenerParaActualizarAsync(int idFactura)
        {
            return await _context.Facturas
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(FacturaEntity factura)
        {
            await _context.Facturas.AddAsync(factura);
        }

        public async Task EliminarAsync(int idFactura)
        {
            var factura = await _context.Facturas
                .FirstOrDefaultAsync(f => f.IdFactura == idFactura);

            if (factura == null) return;

            factura.FacEsEliminado = true;
            factura.FacEstado = FacturaEstados.Inactiva;
            factura.FacFechaEliminacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
