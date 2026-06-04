using Microsoft.EntityFrameworkCore;
using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataAccess.Context;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

namespace Rentix.Localizaciones.DataAccess.Repositories;

public class CiudadRepository : ICiudadRepository
{
    private readonly RentixLocalizacionesDbContext _context;

    public CiudadRepository(RentixLocalizacionesDbContext context) => _context = context;

    public async Task<CiudadEntity?> ObtenerPorIdAsync(int idCiudad)
    {
        return await _context.Ciudades
            .AsNoTracking()
            .Include(c => c.Pais)
            .FirstOrDefaultAsync(c => c.IdCiudad == idCiudad);
    }

    public async Task<CiudadEntity?> ObtenerParaActualizarAsync(int idCiudad)
    {
        return await _context.Ciudades
            .FirstOrDefaultAsync(c => c.IdCiudad == idCiudad);
    }

    public async Task<List<CiudadEntity>> ListarAsync(bool soloActivos = false)
    {
        IQueryable<CiudadEntity> q = _context.Ciudades
            .AsNoTracking()
            .Include(c => c.Pais);

        if (soloActivos)
            q = q.Where(c => c.EstadoCiudad == CatalogoEstados.Activo && c.Pais.EstadoPais == CatalogoEstados.Activo);

        return await q
            .OrderBy(c => c.EstadoCiudad)
            .ThenBy(c => c.NombreCiudad)
            .ToListAsync();
    }

    public async Task<List<CiudadEntity>> ListarPorPaisAsync(int idPais, bool soloActivos = false)
    {
        IQueryable<CiudadEntity> q = _context.Ciudades
            .AsNoTracking()
            .Include(c => c.Pais)
            .Where(c => c.IdPais == idPais);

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
                (excludeIdCiudad == null || c.IdCiudad != excludeIdCiudad) &&
                c.NombreCiudad.ToLower() == n.ToLower());
    }

    public async Task<int> ContarLocalizacionesCatalogoActivasPorCiudadAsync(int idCiudad)
    {
        return await _context.Localizaciones.CountAsync(l =>
            l.IdCiudad == idCiudad &&
            l.EstadoLocalizacion == CatalogoEstados.Activo);
    }

    public async Task InsertarAsync(CiudadEntity ciudad) => await _context.Ciudades.AddAsync(ciudad);
}
