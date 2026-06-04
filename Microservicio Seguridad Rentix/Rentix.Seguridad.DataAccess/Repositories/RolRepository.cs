using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Repositories.Interfaces;

namespace Rentix.Seguridad.DataAccess.Repositories;

public class RolRepository : IRolRepository
{
    private readonly RentixSeguridadDbContext _context;

    public RolRepository(RentixSeguridadDbContext context) => _context = context;

    public Task<RolEntity?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default) =>
        _context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.IdRol == idRol, cancellationToken);

    public Task<RolEntity?> ObtenerActivoPorNombreNormalizadoAsync(string nombreRol, CancellationToken cancellationToken = default)
    {
        var key = nombreRol.Trim().ToUpperInvariant();
        return _context.Roles.AsNoTracking().FirstOrDefaultAsync(r =>
            r.NombreRol.ToUpper() == key &&
            r.Activo &&
            r.EstadoRol.ToUpper() == RolEstados.Activo, cancellationToken);
    }

    public Task<RolEntity?> ObtenerParaActualizarAsync(int idRol, CancellationToken cancellationToken = default) =>
        _context.Roles.FirstOrDefaultAsync(r => r.IdRol == idRol, cancellationToken);

    public Task<List<RolEntity>> ListarAsync(CancellationToken cancellationToken = default) =>
        _context.Roles.AsNoTracking().OrderBy(r => r.NombreRol).ToListAsync(cancellationToken);

    public async Task InsertarAsync(RolEntity rol, CancellationToken cancellationToken = default) =>
        await _context.Roles.AddAsync(rol, cancellationToken);

    public async Task EliminarLogicoAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var rol = await _context.Roles.FirstOrDefaultAsync(r => r.IdRol == idRol, cancellationToken);
        if (rol is null) return;
        rol.EsEliminado = true;
        rol.EstadoRol = RolEstados.Inactivo;
        rol.Activo = false;
        rol.FechaModificacionUtc = DateTime.UtcNow;
        rol.RowVersion = checked(rol.RowVersion + 1);
    }
}
