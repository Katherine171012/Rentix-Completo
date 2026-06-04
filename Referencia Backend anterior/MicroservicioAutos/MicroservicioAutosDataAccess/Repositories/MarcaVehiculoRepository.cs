using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class MarcaVehiculoRepository : IMarcaVehiculoRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public MarcaVehiculoRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<MarcaVehiculoEntity?> ObtenerPorIdAsync(int idMarca)
        {
            return await _context.MarcasVehiculos
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdMarca == idMarca && !m.EsEliminado);
        }

        public async Task<MarcaVehiculoEntity?> ObtenerParaActualizarAsync(int idMarca)
        {
            return await _context.MarcasVehiculos
                .FirstOrDefaultAsync(m => m.IdMarca == idMarca && !m.EsEliminado);
        }

        public async Task<List<MarcaVehiculoEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.MarcasVehiculos.AsNoTracking().Where(m => !m.EsEliminado);
            if (soloActivos)
                q = q.Where(m => m.EstadoMarca == CatalogoEstados.Activo);

            return await q
                .OrderBy(m => m.EstadoMarca)
                .ThenBy(m => m.NombreMarca)
                .ToListAsync();
        }

        public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca)
        {
            var n = nombre.Trim();
            return await _context.MarcasVehiculos
                .AnyAsync(m =>
                    !m.EsEliminado &&
                    (excludeIdMarca == null || m.IdMarca != excludeIdMarca) &&
                    m.NombreMarca.ToLower() == n.ToLower());
        }

        public async Task<int> ContarVehiculosOperativosPorMarcaAsync(int idMarca)
        {
            return await _context.Vehiculos.CountAsync(v =>
                v.IdMarca == idMarca &&
                !v.EsEliminado &&
                v.EstadoVehiculo != VehiculoEstados.Inactivo);
        }

        public async Task InsertarAsync(MarcaVehiculoEntity marca)
        {
            await _context.MarcasVehiculos.AddAsync(marca);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
