using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataManagement.Interfaces;
using Rentix.Catalogo.DataManagement.Mappers;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Services;

public class MarcaVehiculoDataService : IMarcaVehiculoDataService
{
    private readonly IUnitOfWork _uow;

    public MarcaVehiculoDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<MarcaVehiculoDataModel?> ObtenerPorIdAsync(int idMarca, CancellationToken cancellationToken = default)
    {
        var e = await _uow.MarcasVehiculos.ObtenerPorIdAsync(idMarca, cancellationToken);
        return e is null ? null : MarcaVehiculoDataMapper.ToDataModel(e);
    }

    public async Task<List<MarcaVehiculoDataModel>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var list = await _uow.MarcasVehiculos.ListarAsync(soloActivos, cancellationToken);
        return list.Select(MarcaVehiculoDataMapper.ToDataModel).ToList();
    }

    public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdMarca, CancellationToken cancellationToken = default) =>
        _uow.MarcasVehiculos.ExisteNombreNormalizadoAsync(nombre, excludeIdMarca, cancellationToken);

    public Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdMarca, CancellationToken cancellationToken = default) =>
        _uow.MarcasVehiculos.ExisteCodigoNormalizadoAsync(codigo, excludeIdMarca, cancellationToken);

    public Task<int> ContarVehiculosNoInactivosPorMarcaAsync(int idMarca, CancellationToken cancellationToken = default) =>
        _uow.MarcasVehiculos.ContarVehiculosNoInactivosPorMarcaAsync(idMarca, cancellationToken);

    public async Task<MarcaVehiculoDataModel> CrearAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        model.MarcaGuid = model.MarcaGuid == default ? Guid.NewGuid() : model.MarcaGuid;
        var entity = MarcaVehiculoDataMapper.ToEntity(model);
        entity.EstadoMarca = CatalogoEstados.Activo;
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        await _uow.MarcasVehiculos.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return MarcaVehiculoDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(MarcaVehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.MarcasVehiculos.ObtenerParaActualizarAsync(model.IdMarca, cancellationToken)
            ?? throw new KeyNotFoundException($"Marca {model.IdMarca} no encontrada.");
        entity.CodigoMarca = model.CodigoMarca.Trim().ToUpperInvariant();
        entity.NombreMarca = model.NombreMarca.Trim();
        entity.DescripcionMarca = string.IsNullOrWhiteSpace(model.DescripcionMarca) ? null : model.DescripcionMarca.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idMarca, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.MarcasVehiculos.ObtenerParaActualizarAsync(idMarca, cancellationToken)
            ?? throw new KeyNotFoundException($"Marca {idMarca} no encontrada.");
        entity.EstadoMarca = CatalogoEstados.Inactivo;
        entity.EsEliminado = false;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
