using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataManagement.Interfaces;
using Rentix.Catalogo.DataManagement.Mappers;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Services;

public class CategoriaVehiculoDataService : ICategoriaVehiculoDataService
{
    private readonly IUnitOfWork _uow;

    public CategoriaVehiculoDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<CategoriaVehiculoDataModel?> ObtenerPorIdAsync(int idCategoria, CancellationToken cancellationToken = default)
    {
        var e = await _uow.CategoriasVehiculos.ObtenerPorIdAsync(idCategoria, cancellationToken);
        return e is null ? null : CategoriaVehiculoDataMapper.ToDataModel(e);
    }

    public async Task<List<CategoriaVehiculoDataModel>> ListarAsync(bool soloActivos, CancellationToken cancellationToken = default)
    {
        var list = await _uow.CategoriasVehiculos.ListarAsync(soloActivos, cancellationToken);
        return list.Select(CategoriaVehiculoDataMapper.ToDataModel).ToList();
    }

    public Task<bool> ExisteNombreNormalizadoAsync(string nombre, int? excludeIdCategoria, CancellationToken cancellationToken = default) =>
        _uow.CategoriasVehiculos.ExisteNombreNormalizadoAsync(nombre, excludeIdCategoria, cancellationToken);

    public Task<bool> ExisteCodigoNormalizadoAsync(string codigo, int? excludeIdCategoria, CancellationToken cancellationToken = default) =>
        _uow.CategoriasVehiculos.ExisteCodigoNormalizadoAsync(codigo, excludeIdCategoria, cancellationToken);

    public Task<int> ContarVehiculosNoInactivosPorCategoriaAsync(int idCategoria, CancellationToken cancellationToken = default) =>
        _uow.CategoriasVehiculos.ContarVehiculosNoInactivosPorCategoriaAsync(idCategoria, cancellationToken);

    public async Task<CategoriaVehiculoDataModel> CrearAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        model.CategoriaGuid = model.CategoriaGuid == default ? Guid.NewGuid() : model.CategoriaGuid;
        var entity = CategoriaVehiculoDataMapper.ToEntity(model);
        entity.EstadoCategoria = CatalogoEstados.Activo;
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        await _uow.CategoriasVehiculos.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return CategoriaVehiculoDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(CategoriaVehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.CategoriasVehiculos.ObtenerParaActualizarAsync(model.IdCategoria, cancellationToken)
            ?? throw new KeyNotFoundException($"Categoría {model.IdCategoria} no encontrada.");
        entity.CodigoCategoria = model.CodigoCategoria.Trim().ToUpperInvariant();
        entity.NombreCategoria = model.NombreCategoria.Trim();
        entity.DescripcionCategoria = string.IsNullOrWhiteSpace(model.DescripcionCategoria) ? null : model.DescripcionCategoria.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idCategoria, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.CategoriasVehiculos.ObtenerParaActualizarAsync(idCategoria, cancellationToken)
            ?? throw new KeyNotFoundException($"Categoría {idCategoria} no encontrada.");
        entity.EstadoCategoria = CatalogoEstados.Inactivo;
        entity.EsEliminado = false;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
