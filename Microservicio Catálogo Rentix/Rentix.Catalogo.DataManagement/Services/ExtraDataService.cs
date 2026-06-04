using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataManagement.Interfaces;
using Rentix.Catalogo.DataManagement.Mappers;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Services;

public class ExtraDataService : IExtraDataService
{
    private readonly IUnitOfWork _uow;

    public ExtraDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<ExtraDataModel?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Extras.ObtenerPorIdAsync(idExtra, cancellationToken);
        return e is null ? null : ExtraDataMapper.ToDataModel(e);
    }

    public async Task<List<ExtraDataModel>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Extras.ListarAsync(soloActivos, cancellationToken);
        return list.Select(ExtraDataMapper.ToDataModel).ToList();
    }

    public Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdExtra, CancellationToken cancellationToken = default) =>
        _uow.Extras.ExisteCodigoNormalizadoAsync(codigo, excludeIdExtra, cancellationToken);

    public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdExtra, CancellationToken cancellationToken = default) =>
        _uow.Extras.ExisteNombreNormalizadoAsync(nombre, excludeIdExtra, cancellationToken);

    public async Task<ExtraDataModel> CrearAsync(ExtraDataModel model, CancellationToken cancellationToken = default)
    {
        model.ExtraGuid = model.ExtraGuid == default ? Guid.NewGuid() : model.ExtraGuid;
        var entity = ExtraDataMapper.ToEntity(model);
        entity.EstadoExtra = CatalogoEstados.Activo;
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        await _uow.Extras.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return ExtraDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ExtraDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Extras.ObtenerParaActualizarAsync(model.IdExtra, cancellationToken)
            ?? throw new KeyNotFoundException($"Extra {model.IdExtra} no encontrado.");
        entity.NombreExtra = model.NombreExtra.Trim();
        entity.DescripcionExtra = model.DescripcionExtra.Trim();
        entity.ValorFijo = model.ValorFijo;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int idExtra, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Extras.ObtenerParaActualizarAsync(idExtra, cancellationToken)
            ?? throw new KeyNotFoundException($"Extra {idExtra} no encontrado.");
        entity.EsEliminado = true;
        entity.EstadoExtra = CatalogoEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
