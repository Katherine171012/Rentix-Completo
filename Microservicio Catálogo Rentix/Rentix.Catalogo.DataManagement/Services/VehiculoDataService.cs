using Rentix.Catalogo.DataAccess.Constants;
using Rentix.Catalogo.DataManagement.Common;
using Rentix.Catalogo.DataManagement.Interfaces;
using Rentix.Catalogo.DataManagement.Mappers;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Services;

public class VehiculoDataService : IVehiculoDataService
{
    private readonly IUnitOfWork _uow;

    public VehiculoDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<VehiculoDataModel?> ObtenerPorIdAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Vehiculos.ObtenerPorIdAsync(idVehiculo, cancellationToken);
        return e is null ? null : VehiculoDataMapper.ToDataModel(e);
    }

    public async Task<VehiculoDataModel?> ObtenerPorIdIgnorandoFiltroAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Vehiculos.ObtenerPorIdIgnorandoFiltroAsync(idVehiculo, cancellationToken);
        return e is null ? null : VehiculoDataMapper.ToDataModel(e);
    }

    public async Task<List<VehiculoDataModel>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default)
    {
        var entities = await _uow.Vehiculos.ListarConRelacionesAsync(cancellationToken);
        var query = entities.AsQueryable();
        if (soloActivos)
            query = query.Where(v => !VehiculoEstados.EsInactivo(v.EstadoVehiculo));
        query = inactivosAlFinal && !soloActivos
            ? query.OrderBy(v => VehiculoEstados.EsInactivo(v.EstadoVehiculo) ? 1 : 0).ThenBy(v => v.ModeloVehiculo)
            : query.OrderBy(v => v.ModeloVehiculo);
        return query.Select(VehiculoDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<VehiculoDataModel>> BuscarPaginadoAsync(VehiculoFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var todos = await _uow.Vehiculos.ListarConRelacionesAsync(cancellationToken);
        var query = todos.AsQueryable();
        if (filtro.SoloActivos)
            query = query.Where(v => !VehiculoEstados.EsInactivo(v.EstadoVehiculo));

        if (!string.IsNullOrWhiteSpace(filtro.Parametro))
        {
            var p = filtro.Parametro.Trim();
            query = query.Where(v =>
                v.ModeloVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                v.PlacaVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                v.CodigoInternoVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase) ||
                v.ColorVehiculo.Contains(p, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filtro.PlacaVehiculo))
            query = query.Where(v => v.PlacaVehiculo.Contains(filtro.PlacaVehiculo, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(filtro.CodigoInternoVehiculo))
            query = query.Where(v => v.CodigoInternoVehiculo.Contains(filtro.CodigoInternoVehiculo, StringComparison.OrdinalIgnoreCase));

        if (filtro.IdMarca.HasValue)
            query = query.Where(v => v.IdMarca == filtro.IdMarca.Value);

        if (filtro.IdCategoria.HasValue)
            query = query.Where(v => v.IdCategoria == filtro.IdCategoria.Value);

        if (filtro.LocalizacionActual.HasValue)
            query = query.Where(v => v.LocalizacionActual == filtro.LocalizacionActual.Value);

        if (!string.IsNullOrWhiteSpace(filtro.EstadoVehiculo))
        {
            var estadoFiltro = VehiculoEstados.Normalizar(filtro.EstadoVehiculo);
            if (!VehiculoEstados.EsEstadoValido(estadoFiltro))
                throw new InvalidOperationException($"Estado de vehículo inválido: {filtro.EstadoVehiculo}. Use ACT o INA.");
            query = query.Where(v => string.Equals(v.EstadoVehiculo, estadoFiltro, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(filtro.TipoCombustible))
            query = query.Where(v => v.TipoCombustible == filtro.TipoCombustible);

        if (!string.IsNullOrWhiteSpace(filtro.TipoTransmision))
        {
            var tx = filtro.TipoTransmision.Trim();
            query = query.Where(v =>
                v.TipoTransmision != null &&
                string.Equals(v.TipoTransmision, tx, StringComparison.OrdinalIgnoreCase));
        }

        var sort = filtro.SortPrecio?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(sort))
        {
            if (filtro.InactivosAlFinal && !filtro.SoloActivos)
                query = query.OrderBy(v => VehiculoEstados.EsInactivo(v.EstadoVehiculo) ? 1 : 0).ThenBy(v => v.ModeloVehiculo);
            else
                query = query.OrderBy(v => v.ModeloVehiculo);
        }
        else if (sort == "precio_desc")
            query = query.OrderByDescending(v => v.PrecioBaseDia).ThenBy(v => v.IdVehiculo);
        else if (sort == "precio_asc")
            query = query.OrderBy(v => v.PrecioBaseDia).ThenBy(v => v.IdVehiculo);
        else
            throw new InvalidOperationException($"SortPrecio inválido: {filtro.SortPrecio}. Use precio_asc o precio_desc.");

        var total = query.Count();
        var pageSize = Math.Max(1, filtro.PageSize);
        var pageNumber = Math.Max(1, filtro.PageNumber);
        var items = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(VehiculoDataMapper.ToDataModel)
            .ToList();

        return new DataPagedResult<VehiculoDataModel>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = total
        };
    }

    public Task<bool> ExistePlacaCualquierEstadoAsync(string placaVehiculo, int? excludeIdVehiculo, CancellationToken cancellationToken = default) =>
        _uow.Vehiculos.ExistePlacaCualquierEstadoAsync(placaVehiculo, excludeIdVehiculo, cancellationToken);

    public Task<bool> ExisteCodigoInternoCualquierEstadoAsync(string codigoInterno, int? excludeIdVehiculo, CancellationToken cancellationToken = default) =>
        _uow.Vehiculos.ExisteCodigoInternoCualquierEstadoAsync(codigoInterno, excludeIdVehiculo, cancellationToken);

    public async Task<VehiculoDataModel> CrearAsync(VehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        model.VehiculoGuid = model.VehiculoGuid == default ? Guid.NewGuid() : model.VehiculoGuid;
        model.PlacaVehiculo = model.PlacaVehiculo.Trim().ToUpperInvariant();
        var codigoSolicitado = model.CodigoInternoVehiculo?.Trim();
        if (string.IsNullOrEmpty(codigoSolicitado))
            model.CodigoInternoVehiculo = await GenerarCodigoInternoUnicoAsync(cancellationToken);
        else
            model.CodigoInternoVehiculo = codigoSolicitado.ToUpperInvariant();

        model.EstadoVehiculo = VehiculoEstados.Activo;
        model.EsEliminado = false;
        if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
            model.OrigenRegistro = "API";

        var entity = VehiculoDataMapper.ToEntity(model);
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.ImagenReferencialUrl = string.IsNullOrWhiteSpace(entity.ImagenReferencialUrl) ? null : entity.ImagenReferencialUrl.Trim();
        await _uow.Vehiculos.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return (await ObtenerPorIdAsync(entity.IdVehiculo, cancellationToken))!;
    }

    public async Task ActualizarAsync(VehiculoDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Vehiculos.ObtenerParaActualizarAsync(model.IdVehiculo, cancellationToken)
            ?? throw new KeyNotFoundException($"Vehículo {model.IdVehiculo} no encontrado.");
        entity.PlacaVehiculo = model.PlacaVehiculo.Trim().ToUpperInvariant();
        entity.ImagenReferencialUrl = string.IsNullOrWhiteSpace(model.ImagenVehiculo) ? null : model.ImagenVehiculo.Trim();
        entity.IdMarca = model.IdMarca;
        entity.IdCategoria = model.IdCategoria;
        entity.LocalizacionActual = model.LocalizacionActual;
        entity.ModeloVehiculo = model.ModeloVehiculo.Trim();
        entity.AnioFabricacion = model.AnioFabricacion;
        entity.ColorVehiculo = model.ColorVehiculo.Trim();
        entity.TipoCombustible = model.TipoCombustible.Trim();
        entity.TipoTransmision = model.TipoTransmision.Trim();
        entity.CapacidadPasajeros = model.CapacidadPasajeros;
        entity.CapacidadMaletas = model.CapacidadMaletas;
        entity.NumeroPuertas = model.NumeroPuertas;
        entity.PrecioBaseDia = model.PrecioBaseDia;
        entity.KilometrajeActual = model.KilometrajeActual;
        entity.ObservacionesGenerales = string.IsNullOrWhiteSpace(model.ObservacionesGenerales) ? null : model.ObservacionesGenerales.Trim();
        var estadoNormalizado = VehiculoEstados.Normalizar(model.EstadoVehiculo);
        if (!VehiculoEstados.EsEstadoValido(estadoNormalizado))
            throw new InvalidOperationException($"Estado de vehículo inválido: {model.EstadoVehiculo}. Use ACT o INA.");
        entity.EstadoVehiculo = estadoNormalizado;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Vehiculos.ObtenerParaActualizarAsync(idVehiculo, cancellationToken)
            ?? throw new KeyNotFoundException($"Vehículo {idVehiculo} no encontrado.");
        entity.EsEliminado = true;
        entity.EstadoVehiculo = VehiculoEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task ReactivarAsync(int idVehiculo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Vehiculos.ObtenerParaActualizarAsync(idVehiculo, cancellationToken)
            ?? throw new KeyNotFoundException($"Vehículo {idVehiculo} no encontrado.");
        entity.EsEliminado = false;
        entity.EstadoVehiculo = VehiculoEstados.Activo;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> GenerarCodigoInternoUnicoAsync(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 25; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var codigo = "V" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
            if (!await _uow.Vehiculos.ExisteCodigoInternoCualquierEstadoAsync(codigo, null, cancellationToken))
                return codigo;
        }

        throw new InvalidOperationException("No se pudo generar un código interno único para el vehículo.");
    }
}
