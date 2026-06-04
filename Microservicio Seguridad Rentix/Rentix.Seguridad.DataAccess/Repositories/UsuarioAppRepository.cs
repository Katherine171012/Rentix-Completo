using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataAccess.Context;
using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataAccess.Repositories.Interfaces;

namespace Rentix.Seguridad.DataAccess.Repositories;

public class UsuarioAppRepository : IUsuarioAppRepository
{
    private readonly RentixSeguridadDbContext _context;

    public UsuarioAppRepository(RentixSeguridadDbContext context) => _context = context;

    public Task<UsuarioAppEntity?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default) =>
        _context.UsuariosApp.AsNoTracking().FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);

    public Task<UsuarioAppEntity?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        _context.UsuariosApp.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

    public Task<UsuarioAppEntity?> ObtenerPorUsernameIgnoreCaseAsync(string username, CancellationToken cancellationToken = default)
    {
        var key = username.Trim();
        return _context.UsuariosApp.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username.ToLower() == key.ToLower(), cancellationToken);
    }

    public Task<UsuarioAppEntity?> ObtenerPorCorreoIgnoreCaseAsync(string correo, CancellationToken cancellationToken = default)
    {
        var key = correo.Trim().ToLowerInvariant();
        return _context.UsuariosApp.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Correo.ToLower() == key, cancellationToken);
    }

    public Task<UsuarioAppEntity?> ObtenerPorIdClienteAsync(int idCliente, CancellationToken cancellationToken = default) =>
        _context.UsuariosApp.AsNoTracking().FirstOrDefaultAsync(u => u.IdCliente == idCliente, cancellationToken);

    public Task<List<UsuarioAppEntity>> ListarAsync(CancellationToken cancellationToken = default) =>
        _context.UsuariosApp.AsNoTracking().OrderBy(u => u.Username).ToListAsync(cancellationToken);

    public Task<UsuarioAppEntity?> ObtenerParaActualizarAsync(int idUsuario, CancellationToken cancellationToken = default) =>
        _context.UsuariosApp.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);

    public async Task InsertarAsync(UsuarioAppEntity usuario, CancellationToken cancellationToken = default) =>
        await _context.UsuariosApp.AddAsync(usuario, cancellationToken);

    public async Task EliminarLogicoAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var usuario = await _context.UsuariosApp.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);
        if (usuario is null) return;
        usuario.EsEliminado = true;
        usuario.EstadoUsuario = UsuarioEstados.Inactivo;
        usuario.Activo = false;
        usuario.FechaModificacionUtc = DateTime.UtcNow;
        usuario.RowVersion = checked(usuario.RowVersion + 1);
    }

    public async Task ReactivarAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var usuario = await _context.UsuariosApp.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);
        if (usuario is null) return;
        usuario.EsEliminado = false;
        usuario.EstadoUsuario = UsuarioEstados.Activo;
        usuario.Activo = true;
        usuario.FechaModificacionUtc = DateTime.UtcNow;
        usuario.RowVersion = checked(usuario.RowVersion + 1);
    }

    public async Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario, CancellationToken cancellationToken = default)
    {
        var usuario = await _context.UsuariosApp.FirstOrDefaultAsync(u => u.IdUsuario == idUsuario, cancellationToken);
        if (usuario is null) return;
        usuario.PasswordHash = passwordHash;
        usuario.PasswordSalt = passwordSalt;
        usuario.ModificadoPorUsuario = modificadoPorUsuario;
        usuario.FechaModificacionUtc = DateTime.UtcNow;
        usuario.RowVersion = checked(usuario.RowVersion + 1);
    }
}
