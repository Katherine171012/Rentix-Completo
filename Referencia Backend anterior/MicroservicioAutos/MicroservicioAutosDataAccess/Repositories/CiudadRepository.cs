using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class CiudadRepository : ICiudadRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public CiudadRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        public async Task<CiudadEntity?> ObtenerPorIdAsync(int idCiudad)
        {
            return await _context.Ciudades
                .AsNoTracking()
                .Include(c => c.Pais)
                .FirstOrDefaultAsync(c => c.IdCiudad == idCiudad && !c.EsEliminado);
        }

        public async Task<CiudadEntity?> ObtenerParaActualizarAsync(int idCiudad)
        {
            return await _context.Ciudades
                .FirstOrDefaultAsync(c => c.IdCiudad == idCiudad && !c.EsEliminado);
        }

        public async Task<List<CiudadEntity>> ListarAsync(bool soloActivos = false)
        {
            var q = _context.Ciudades
                .AsNoTracking()
                .Include(c => c.Pais)
                .Where(c => !c.EsEliminado);

            if (soloActivos)
                q = q.Where(c => c.EstadoCiudad == CatalogoEstados.Activo && c.Pais.EstadoPais == CatalogoEstados.Activo);

            return await q
                .OrderBy(c => c.EstadoCiudad)
                .ThenBy(c => c.NombreCiudad)
                .ToListAsync();
        }

        public async Task<List<CiudadEntity>> ListarPorPaisAsync(int idPais, bool soloActivos = false)
        {
            var q = _context.Ciudades
                .AsNoTracking()
                .Include(c => c.Pais)
                .Where(c => c.IdPais == idPais && !c.EsEliminado);

            if (soloActivos)
                q = q.Where(c => c.EstadoCiudad == CatalogoEstados.Activo && c.Pais.EstadoPais == CatalogoEstados.Activo);

            return await q
                .OrderBy(c => c.NombreCiudad)
                .ToListAsync();
        }

        public async Task<bool> ExisteNombreEnPaisNormalizadoAsync(int idPais, string nombreCiudad, int? excludeIdCiudad)
        {
            var n = nombreCiudad.Trim();
            return await _context.Ciudades
                .AnyAsync(c =>
                    c.IdPais == idPais &&
                    !c.EsEliminado &&
                    (excludeIdCiudad == null || c.IdCiudad != excludeIdCiudad) &&
                    c.NombreCiudad.ToLower() == n.ToLower());
        }

        public async Task<int> ContarLocalizacionesCatalogoActivasPorCiudadAsync(int idCiudad)
        {
            return await _context.Localizaciones.CountAsync(l =>
                l.IdCiudad == idCiudad &&
                !l.EsEliminado &&
                l.EstadoLocalizacion == CatalogoEstados.Activo);
        }

        public async Task InsertarAsync(CiudadEntity ciudad)
        {
            await _context.Ciudades.AddAsync(ciudad);
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
