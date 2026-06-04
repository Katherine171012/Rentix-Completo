using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataManagement.Common;
using Rentix.Localizaciones.DataManagement.Interfaces;
using Rentix.Localizaciones.DataManagement.Mappers;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.DataManagement.Services;

public class LocalizacionDataService : ILocalizacionDataService
{
    private readonly IUnitOfWork _uow;

    public LocalizacionDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<LocalizacionDataModel?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Localizaciones.ObtenerPorIdAsync(idLocalizacion, cancellationToken);
        return entity is null ? null : LocalizacionDataMapper.ToDataModel(entity);
    }

    public async Task<List<LocalizacionDataModel>> ListarAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        var entities = await _uow.Localizaciones.ListarAsync(soloActivos, cancellationToken);
        return entities.Select(LocalizacionDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<LocalizacionDataModel>> BuscarPaginadoAsync(LocalizacionFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _uow.Localizaciones.BuscarPaginadoAsync(
            filtro.IdCiudad,
            filtro.SoloActivos,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);

        return new DataPagedResult<LocalizacionDataModel>
        {
            Items = items.Select(LocalizacionDataMapper.ToDataModel).ToList(),
            PageNumber = Math.Max(filtro.PageNumber, 1),
            PageSize = Math.Max(filtro.PageSize, 1),
            TotalRecords = (int)total
        };
    }

    public async Task<LocalizacionDataModel> CrearAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default)
    {
        model.LocalizacionGuid = model.LocalizacionGuid == default ? Guid.NewGuid() : model.LocalizacionGuid;

        if (string.IsNullOrWhiteSpace(model.CodigoLocalizacion))
            model.CodigoLocalizacion = await GenerarCodigoLocalizacionUnicoAsync(cancellationToken);

        model.EstadoLocalizacion = CatalogoEstados.Activo;
        model.EsEliminado = false;
        model.FechaRegistroUtc = DateTime.UtcNow;
        if (string.IsNullOrWhiteSpace(model.OrigenRegistro))
            model.OrigenRegistro = "API";

        var entity = LocalizacionDataMapper.ToEntity(model);
        if (entity.RowVersion == 0)
            entity.RowVersion = 1;
        await _uow.Localizaciones.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return LocalizacionDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(LocalizacionDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Localizaciones.ObtenerParaActualizarAsync(model.IdLocalizacion, cancellationToken)
            ?? throw new KeyNotFoundException($"Localizacion {model.IdLocalizacion} no encontrada.");

        entity.NombreLocalizacion = model.NombreLocalizacion;
        entity.IdCiudad = model.IdCiudad;
        entity.DireccionLocalizacion = model.DireccionLocalizacion;
        entity.TelefonoContacto = model.TelefonoContacto;
        entity.CorreoContacto = model.CorreoContacto;
        entity.HorarioAtencion = model.HorarioAtencion;
        entity.ZonaHoraria = model.ZonaHoraria;
        entity.EstadoLocalizacion = model.EstadoLocalizacion;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();

        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EliminarLogicoAsync(int idLocalizacion, CancellationToken cancellationToken = default)
    {
        await _uow.Localizaciones.EliminarAsync(idLocalizacion, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> GenerarCodigoLocalizacionUnicoAsync(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 25; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var codigo = "L" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
            if (!await _uow.Localizaciones.ExisteCodigoCualquierEstadoAsync(codigo, cancellationToken))
                return codigo;
        }

        throw new InvalidOperationException("No se pudo generar un código único de localización.");
    }
}
