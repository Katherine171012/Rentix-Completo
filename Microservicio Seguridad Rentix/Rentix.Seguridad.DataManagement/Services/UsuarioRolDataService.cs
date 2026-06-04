using Rentix.Seguridad.DataManagement.Interfaces;
using Rentix.Seguridad.DataManagement.Mappers;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Services;

public class UsuarioRolDataService : IUsuarioRolDataService
{
    private readonly IUnitOfWork _uow;

    public UsuarioRolDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<UsuarioRolDataModel?> ObtenerPorIdAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
    {
        var e = await _uow.UsuariosRoles.ObtenerPorIdAsync(idUsuarioRol, cancellationToken);
        return e is null ? null : UsuarioRolDataMapper.ToDataModel(e);
    }

    public async Task<List<UsuarioRolDataModel>> ListarPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
    {
        var list = await _uow.UsuariosRoles.ListarPorUsuarioAsync(idUsuario, cancellationToken);
        return list.Select(UsuarioRolDataMapper.ToDataModel).ToList();
    }

    public async Task CrearAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = UsuarioRolDataMapper.ToEntity(model);
        entity.IdUsuarioRol = 0;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        await _uow.UsuariosRoles.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
    {
        await _uow.UsuariosRoles.EliminarAsync(idUsuarioRol, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
        string nombreRolNormalizado,
        int? excluirIdUsuarioRol,
        int? excluirIdUsuario,
        CancellationToken cancellationToken = default) =>
        _uow.UsuariosRoles.ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
            nombreRolNormalizado, excluirIdUsuarioRol, excluirIdUsuario, cancellationToken);

    public Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado, CancellationToken cancellationToken = default) =>
        _uow.UsuariosRoles.UsuarioTieneAsignacionActivaPorNombreRolAsync(idUsuario, nombreRolNormalizado, cancellationToken);
}
