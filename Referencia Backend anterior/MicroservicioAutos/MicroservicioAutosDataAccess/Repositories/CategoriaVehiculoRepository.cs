using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class CategoriaVehiculoRepository : ICategoriaVehiculoRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public CategoriaVehiculoRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<CategoriaVehiculoEntity?> ObtenerPorIdAsync(int idCategoria)
        {
            return await _context.CategoriasVehiculos
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCategoria == idCategoria && !c.EsEliminado);
        }

        public async Task<CategoriaVehiculoEntity?> ObtenerParaActualizarAsync(int idCategoria)
        {
            return await _context.CategoriasVehiculos
                .FirstOrDefaultAsync(c => c.IdCategoria == idCategoria && !c.EsEliminado);
        }

        public async Task<List<CategoriaVehiculoEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.CategoriasVehiculos.AsNoTracking().Where(c => !c.EsEliminado);
            if (soloActivos)
                q = q.Where(c => c.EstadoCategoria == CatalogoEstados.Activo);

            return await q
                .OrderBy(c => c.EstadoCategoria)
                .ThenBy(c => c.NombreCategoria)
                .ToListAsync();
        }

        public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria)
        {
            var n = nombre.Trim();
            return await _context.CategoriasVehiculos
                .AnyAsync(c =>
                    !c.EsEliminado &&
                    (excludeIdCategoria == null || c.IdCategoria != excludeIdCategoria) &&
                    c.NombreCategoria.ToLower() == n.ToLower());
        }

        public async Task<int> ContarVehiculosOperativosPorCategoriaAsync(int idCategoria)
        {
            return await _context.Vehiculos.CountAsync(v =>
                v.IdCategoria == idCategoria &&
                !v.EsEliminado &&
                v.EstadoVehiculo != VehiculoEstados.Inactivo);
        }

        public async Task InsertarAsync(CategoriaVehiculoEntity categoria)
        {
            await _context.CategoriasVehiculos.AddAsync(categoria);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
