using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class PaisRepository : IPaisRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public PaisRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<PaisEntity?> ObtenerPorIdAsync(int idPais)
        {
            return await _context.Paises
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdPais == idPais && !p.EsEliminado);
        }

        public async Task<PaisEntity?> ObtenerParaActualizarAsync(int idPais)
        {
            return await _context.Paises
                .FirstOrDefaultAsync(p => p.IdPais == idPais && !p.EsEliminado);
        }

        public async Task<List<PaisEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.Paises
                .AsNoTracking()
                .Where(p => !p.EsEliminado);

            if (soloActivos)
                q = q.Where(p => p.EstadoPais == CatalogoEstados.Activo);

            return await q
                .OrderBy(p => p.EstadoPais)
                .ThenBy(p => p.NombrePais)
                .ToListAsync();
        }

        public async Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdPais)
        {
            var n = nombre.Trim();
            return await _context.Paises
                .AnyAsync(p =>
                    !p.EsEliminado &&
                    (excludeIdPais == null || p.IdPais != excludeIdPais) &&
                    p.NombrePais.ToLower() == n.ToLower());
        }

        public async Task<int> ContarCiudadesCatalogoActivasPorPaisAsync(int idPais)
        {
            return await _context.Ciudades.CountAsync(c =>
                c.IdPais == idPais &&
                !c.EsEliminado &&
                c.EstadoCiudad == CatalogoEstados.Activo);
        }

        public async Task InsertarAsync(PaisEntity pais)
        {
            await _context.Paises.AddAsync(pais);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
