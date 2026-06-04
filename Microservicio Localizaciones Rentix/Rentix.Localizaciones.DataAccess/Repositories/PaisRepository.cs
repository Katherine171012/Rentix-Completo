using Microsoft.EntityFrameworkCore;
using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataAccess.Context;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataAccess.Repositories.Interfaces;

namespace Rentix.Localizaciones.DataAccess.Repositories;

public class PaisRepository : IPaisRepository
{
    private readonly RentixLocalizacionesDbContext _context;

    public PaisRepository(RentixLocalizacionesDbContext context) => _context = context;

    public async Task<PaisEntity?> ObtenerPorIdAsync(int idPais)
    {
        return await _context.Paises
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdPais == idPais);
    }

    public async Task<PaisEntity?> ObtenerParaActualizarAsync(int idPais)
    {
        return await _context.Paises
            .FirstOrDefaultAsync(p => p.IdPais == idPais);
    }

    public async Task<List<PaisEntity>> ListarAsync(bool soloActivos = false)
    {
        var q = _context.Paises.AsNoTracking();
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
                (excludeIdPais == null || p.IdPais != excludeIdPais) &&
                p.NombrePais.ToLower() == n.ToLower());
    }

    public async Task<int> ContarCiudadesCatalogoActivasPorPaisAsync(int idPais)
    {
        return await _context.Ciudades.CountAsync(c =>
            c.IdPais == idPais &&
            c.EstadoCiudad == CatalogoEstados.Activo);
    }

    public async Task InsertarAsync(PaisEntity pais) => await _context.Paises.AddAsync(pais);
}
