using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Repositories.Interfaces;

namespace Rentix.Seguridad.DataAccess.Repositories;

public class UsuarioRolRepository : IUsuarioRolRepository
{
    private readonly RentixSeguridadDbContext _context;

    public UsuarioRolRepository(RentixSeguridadDbContext context) => _context = context;

    public Task<UsuarioRolEntity?> ObtenerPorIdAsync(int idUsuarioRol, CancellationToken cancellationToken = default) =>
        _context.UsuariosRoles.AsNoTracking()
            .Include(ur => ur.Usuario)
            .Include(ur => ur.Rol)
            .FirstOrDefaultAsync(ur => ur.IdUsuarioRol == idUsuarioRol, cancellationToken);

    public Task<List<UsuarioRolEntity>> ListarPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default) =>
        _context.UsuariosRoles.AsNoTracking()
            .Include(ur => ur.Rol)
            .Where(ur => ur.IdUsuario == idUsuario)
            .ToListAsync(cancellationToken);

    public async Task InsertarAsync(UsuarioRolEntity usuarioRol, CancellationToken cancellationToken = default) =>
        await _context.UsuariosRoles.AddAsync(usuarioRol, cancellationToken);

    public async Task EliminarAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
    {
        var ur = await _context.UsuariosRoles.FirstOrDefaultAsync(x => x.IdUsuarioRol == idUsuarioRol, cancellationToken);
        if (ur is null) return;
        _context.UsuariosRoles.Remove(ur);
    }

    public Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
        string nombreRolNormalizado,
        int? excluirIdUsuarioRol,
        int? excluirIdUsuario,
        CancellationToken cancellationToken = default)
    {
        var rol = nombreRolNormalizado.Trim().ToUpperInvariant();
        var query = _context.UsuariosRoles.AsNoTracking()
            .Where(ur => ur.Activo && !ur.EsEliminado)
            .Where(ur => ur.Usuario.Activo && !ur.Usuario.EsEliminado)
            .Where(ur => ur.Rol.NombreRol.ToUpper() == rol);

        if (excluirIdUsuarioRol.HasValue)
            query = query.Where(ur => ur.IdUsuarioRol != excluirIdUsuarioRol.Value);
        if (excluirIdUsuario.HasValue)
            query = query.Where(ur => ur.IdUsuario != excluirIdUsuario.Value);

        return query.Select(ur => ur.IdUsuario).Distinct().CountAsync(cancellationToken);
    }

    public Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado, CancellationToken cancellationToken = default)
    {
        var rol = nombreRolNormalizado.Trim().ToUpperInvariant();
        return _context.UsuariosRoles.AsNoTracking()
            .AnyAsync(ur =>
                ur.IdUsuario == idUsuario
                && ur.Activo
                && !ur.EsEliminado
                && ur.Usuario.Activo
                && !ur.Usuario.EsEliminado
                && ur.Rol.NombreRol.ToUpper() == rol, cancellationToken);
    }
}
