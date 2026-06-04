using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataAccess.Repositories;
using Rentix.Clientes.DataManagement.Common;
using Rentix.Clientes.DataManagement.Interfaces;
using Rentix.Clientes.DataManagement.Mappers;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.DataManagement.Services;

public class ConductorDataService : IConductorDataService
{
    private readonly IUnitOfWork _uow;

    public ConductorDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<ConductorDataModel?> ObtenerPorIdAsync(int idConductor, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Conductores.ObtenerPorIdAsync(idConductor, cancellationToken);
        return e is null ? null : ConductorDataMapper.ToDataModel(e);
    }

    public async Task<ConductorDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Conductores.ObtenerPorIdentificacionAsync(numeroIdentificacion, cancellationToken);
        return e is null ? null : ConductorDataMapper.ToDataModel(e);
    }

    public async Task<ConductorDataModel?> ObtenerPorLicenciaAsync(string numeroLicencia, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Conductores.ObtenerPorLicenciaAsync(numeroLicencia, cancellationToken);
        return e is null ? null : ConductorDataMapper.ToDataModel(e);
    }

    public async Task<List<ConductorDataModel>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Conductores.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return list.Select(ConductorDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<ConductorDataModel>> BuscarPaginadoAsync(ConductorFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var f = ToListFilter(filtro);
        var (items, total) = await _uow.Conductores.BuscarPaginadoAsync(f, cancellationToken);
        return new DataPagedResult<ConductorDataModel>
        {
            Items = items.Select(ConductorDataMapper.ToDataModel).ToList(),
            PageNumber = f.PageNumber,
            PageSize = f.PageSize,
            TotalRecords = total
        };
    }

    public Task<bool> ExisteCodigoCualquierEstadoAsync(string codigo, int? excludeIdConductor, CancellationToken cancellationToken = default) =>
        _uow.Conductores.ExisteCodigoCualquierEstadoAsync(codigo, excludeIdConductor, cancellationToken);

    public Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdConductor, CancellationToken cancellationToken = default) =>
        _uow.Conductores.ExisteNumeroIdentificacionCualquierEstadoAsync(numeroIdentificacion, excludeIdConductor, cancellationToken);

    public Task<bool> ExisteNumeroLicenciaCualquierEstadoAsync(string numeroLicencia, int? excludeIdConductor, CancellationToken cancellationToken = default) =>
        _uow.Conductores.ExisteNumeroLicenciaCualquierEstadoAsync(numeroLicencia, excludeIdConductor, cancellationToken);

    public async Task<ConductorDataModel> CrearAsync(ConductorDataModel model, CancellationToken cancellationToken = default)
    {
        model.ConductorGuid = model.ConductorGuid == default ? Guid.NewGuid() : model.ConductorGuid;
        model.TipoIdentificacion = model.TipoIdentificacion.Trim();
        model.NumeroIdentificacion = model.NumeroIdentificacion.Trim();
        model.NumeroLicencia = model.NumeroLicencia.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(model.CodigoConductor))
            model.CodigoConductor = await GenerarCodigoConductorUnicoAsync(cancellationToken);

        var entity = ConductorDataMapper.ToEntity(model);
        entity.EstadoConductor = ClienteEstados.Activo;
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        await _uow.Conductores.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return ConductorDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ConductorDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Conductores.ObtenerParaActualizarAsync(model.IdConductor, cancellationToken)
            ?? throw new KeyNotFoundException($"Conductor {model.IdConductor} no encontrado.");

        entity.ConNombre1 = model.ConNombre1.Trim();
        entity.ConNombre2 = string.IsNullOrWhiteSpace(model.ConNombre2) ? null : model.ConNombre2.Trim();
        entity.ConApellido1 = model.ConApellido1.Trim();
        entity.ConApellido2 = string.IsNullOrWhiteSpace(model.ConApellido2) ? null : model.ConApellido2.Trim();
        entity.NumeroLicencia = model.NumeroLicencia.Trim().ToUpperInvariant();
        entity.FechaVencimientoLicencia = model.FechaVencimientoLicencia;
        entity.EdadConductor = model.EdadConductor;
        entity.ConTelefono = model.ConTelefono.Trim();
        entity.ConCorreo = model.ConCorreo.Trim();
        entity.EstadoConductor = model.EstadoConductor.Trim();
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idConductor, string modificadoPorUsuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Conductores.ObtenerParaActualizarAsync(idConductor, cancellationToken)
            ?? throw new KeyNotFoundException($"Conductor {idConductor} no encontrado.");
        entity.EstadoConductor = ClienteEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = null;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(modificadoPorUsuario) ? "SYSTEM" : modificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> GenerarCodigoConductorUnicoAsync(CancellationToken cancellationToken)
    {
        for (var i = 0; i < 25; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var codigo = "C" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant();
            if (!await _uow.Conductores.ExisteCodigoCualquierEstadoAsync(codigo, null, cancellationToken))
                return codigo;
        }

        throw new InvalidOperationException("No se pudo generar un código único de conductor.");
    }

    private static ConductorListFilter ToListFilter(ConductorFiltroDataModel filtro) => new()
    {
        Parametro = filtro.Parametro,
        Nombre = filtro.Nombre,
        TipoIdentificacion = filtro.TipoIdentificacion,
        NumeroIdentificacion = filtro.NumeroIdentificacion,
        NumeroLicencia = filtro.NumeroLicencia,
        EstadoConductor = filtro.EstadoConductor,
        SoloActivos = filtro.SoloActivos,
        InactivosAlFinal = filtro.InactivosAlFinal,
        PageNumber = filtro.PageNumber,
        PageSize = filtro.PageSize
    };
}
