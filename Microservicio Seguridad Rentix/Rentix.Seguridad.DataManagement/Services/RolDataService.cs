using Rentix.Seguridad.DataAccess.Constants;
using Rentix.Seguridad.DataManagement.Interfaces;
using Rentix.Seguridad.DataManagement.Mappers;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Services;

public class RolDataService : IRolDataService
{
    private readonly IUnitOfWork _uow;

    public RolDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<RolDataModel?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Roles.ObtenerPorIdAsync(idRol, cancellationToken);
        return e is null ? null : RolDataMapper.ToDataModel(e);
    }

    public async Task<RolDataModel?> ObtenerActivoPorNombreNormalizadoAsync(string nombreRol, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Roles.ObtenerActivoPorNombreNormalizadoAsync(nombreRol, cancellationToken);
        return e is null ? null : RolDataMapper.ToDataModel(e);
    }

    public async Task<List<RolDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var list = await _uow.Roles.ListarAsync(cancellationToken);
        return list.Select(RolDataMapper.ToDataModel).ToList();
    }

    public async Task<RolDataModel> CrearAsync(RolDataModel model, CancellationToken cancellationToken = default)
    {
        model.RolGuid = model.RolGuid == default ? Guid.NewGuid() : model.RolGuid;
        var entity = RolDataMapper.ToEntity(model);
        entity.EstadoRol = string.IsNullOrWhiteSpace(entity.EstadoRol) ? RolEstados.Activo : entity.EstadoRol;
        entity.EsEliminado = false;
        entity.Activo = true;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        await _uow.Roles.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return RolDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(RolDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Roles.ObtenerParaActualizarAsync(model.IdRol, cancellationToken)
            ?? throw new KeyNotFoundException($"Rol {model.IdRol} no encontrado.");
        entity.NombreRol = model.NombreRol.Trim();
        entity.DescripcionRol = string.IsNullOrWhiteSpace(model.DescripcionRol) ? null : model.DescripcionRol.Trim();
        entity.EstadoRol = model.EstadoRol.Trim();
        entity.Activo = model.Activo;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? null : model.ModificadoPorUsuario.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int idRol, CancellationToken cancellationToken = default)
    {
        await _uow.Roles.EliminarLogicoAsync(idRol, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
