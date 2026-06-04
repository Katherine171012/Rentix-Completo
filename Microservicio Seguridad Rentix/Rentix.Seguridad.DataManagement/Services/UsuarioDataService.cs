using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataManagement.Interfaces;
using Rentix.Seguridad.DataManagement.Mappers;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Services;

public class UsuarioDataService : IUsuarioDataService
{
    private readonly IUnitOfWork _uow;

    public UsuarioDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<UsuarioDataModel?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Usuarios.ObtenerPorIdAsync(idUsuario, cancellationToken);
        return e is null ? null : UsuarioDataMapper.ToDataModel(e);
    }

    public async Task<UsuarioDataModel?> ObtenerPorUsernameIgnoreCaseAsync(string username, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Usuarios.ObtenerPorUsernameIgnoreCaseAsync(username, cancellationToken);
        return e is null ? null : UsuarioDataMapper.ToDataModel(e);
    }

    public async Task<UsuarioDataModel?> ObtenerPorCorreoIgnoreCaseAsync(string correo, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Usuarios.ObtenerPorCorreoIgnoreCaseAsync(correo, cancellationToken);
        return e is null ? null : UsuarioDataMapper.ToDataModel(e);
    }

    public async Task<UsuarioDataModel?> ObtenerPorIdClienteAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Usuarios.ObtenerPorIdClienteAsync(idCliente, cancellationToken);
        return e is null ? null : UsuarioDataMapper.ToDataModel(e);
    }

    public async Task<List<UsuarioDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var list = await _uow.Usuarios.ListarAsync(cancellationToken);
        return list.Select(UsuarioDataMapper.ToDataModel).ToList();
    }

    public async Task<UsuarioDataModel> CrearAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
    {
        model.UsuarioGuid = model.UsuarioGuid == default ? Guid.NewGuid() : model.UsuarioGuid;
        var entity = UsuarioDataMapper.ToEntity(model);
        entity.EstadoUsuario = string.IsNullOrWhiteSpace(entity.EstadoUsuario) ? UsuarioEstados.Activo : entity.EstadoUsuario;
        entity.EsEliminado = false;
        entity.Activo = true;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        await _uow.Usuarios.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return UsuarioDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Usuarios.ObtenerParaActualizarAsync(model.IdUsuario, cancellationToken)
            ?? throw new KeyNotFoundException($"Usuario {model.IdUsuario} no encontrado.");
        entity.Correo = model.Correo.Trim();
        entity.EstadoUsuario = model.EstadoUsuario.Trim();
        entity.Activo = model.Activo;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? null : model.ModificadoPorUsuario.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await _uow.Usuarios.EliminarLogicoAsync(idUsuario, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task ReactivarAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        await _uow.Usuarios.ReactivarAsync(idUsuario, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario, CancellationToken cancellationToken = default)
    {
        await _uow.Usuarios.ActualizarPasswordAsync(idUsuario, passwordHash, passwordSalt, modificadoPorUsuario, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
