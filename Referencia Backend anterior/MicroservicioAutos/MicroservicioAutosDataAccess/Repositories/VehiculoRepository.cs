using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public VehiculoRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<VehiculoEntity?> ObtenerPorIdAsync(int idVehiculo)
        {
            return await _context.Vehiculos
                .AsNoTracking()
                .Include(v => v.Marca)
                .Include(v => v.Categoria)
                .Include(v => v.Localizacion)
                .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);
        }

        public async Task<VehiculoEntity?> ObtenerPorPlacaAsync(string placa)
        {
            return await _context.Vehiculos
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.PlacaVehiculo == placa);
        }

        public async Task<VehiculoEntity?> ObtenerPorCodigoAsync(string codigoInterno)
        {
            return await _context.Vehiculos
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.CodigoInternoVehiculo == codigoInterno);
        }

        public async Task<List<VehiculoEntity>> ListarAsync()
        {
            return await _context.Vehiculos
                .AsNoTracking()
                .Include(v => v.Marca)
                .Include(v => v.Categoria)
                .Include(v => v.Localizacion)
                .OrderBy(v => v.ModeloVehiculo)
                .ToListAsync();
        }

        public async Task<int> ContarOperativosPorLocalizacionAsync(int idLocalizacion)
        {
            return await _context.Vehiculos.CountAsync(v =>
                v.LocalizacionActual == idLocalizacion &&
                !v.EsEliminado &&
                !string.IsNullOrWhiteSpace(v.EstadoVehiculo) &&
                !string.Equals(v.EstadoVehiculo, VehiculoEstados.Inactivo, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo)
        {
            var placa = placaVehiculo.Trim().ToUpperInvariant();
            return await _context.Vehiculos
                .IgnoreQueryFilters()
                .AnyAsync(v =>
                    v.PlacaVehiculo.ToUpper() == placa &&
                    (excludeIdVehiculo == null || v.IdVehiculo != excludeIdVehiculo));
        }

        public async Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo)
        {
            var codigo = codigoInterno.Trim().ToUpperInvariant();
            return await _context.Vehiculos
                .IgnoreQueryFilters()
                .AnyAsync(v =>
                    v.CodigoInternoVehiculo.ToUpper() == codigo &&
                    (excludeIdVehiculo == null || v.IdVehiculo != excludeIdVehiculo));
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<VehiculoEntity?> ObtenerParaActualizarAsync(int idVehiculo)
        {
            return await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(VehiculoEntity vehiculo)
        {
            await _context.Vehiculos.AddAsync(vehiculo);
        }

        public async Task EliminarAsync(int idVehiculo)
        {
            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);

            if (vehiculo == null) return;

            vehiculo.EsEliminado = true;
            vehiculo.EstadoVehiculo = VehiculoEstados.Inactivo;
        }

        public async Task ReactivarAsync(int idVehiculo)
        {
            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);

            if (vehiculo == null) return;

            vehiculo.EsEliminado = false;
            vehiculo.EstadoVehiculo = VehiculoEstados.Activo;
        }

        public async Task CambiarEstadoAsync(int idVehiculo, string estado)
        {
            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(v => v.IdVehiculo == idVehiculo);

            if (vehiculo == null) return;

            vehiculo.EstadoVehiculo = estado;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
