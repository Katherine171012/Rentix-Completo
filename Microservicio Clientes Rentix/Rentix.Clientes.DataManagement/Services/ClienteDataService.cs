using Microsoft.Extensions.Logging;
using Rentix.Clientes.DataAccess.Constants;
using Rentix.Clientes.DataAccess.Repositories;
using Rentix.Clientes.DataManagement.Common;
using Rentix.Clientes.DataManagement.Interfaces;
using Rentix.Clientes.DataManagement.Mappers;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.DataManagement.Services;

public class ClienteDataService : IClienteDataService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ClienteDataService> _logger;

    public ClienteDataService(IUnitOfWork uow, ILogger<ClienteDataService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<ClienteDataModel?> ObtenerPorIdAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Clientes.ObtenerPorIdAsync(idCliente, cancellationToken);
        return e is null ? null : ClienteDataMapper.ToDataModel(e);
    }

    public async Task<ClienteDataModel?> ObtenerPorIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Clientes.ObtenerPorIdentificacionAsync(numeroIdentificacion, cancellationToken);
        return e is null ? null : ClienteDataMapper.ToDataModel(e);
    }

    public async Task<ClienteDataModel?> ObtenerPorCorreoNormalizadoAsync(string correo, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Clientes.ObtenerPorCorreoNormalizadoAsync(correo, cancellationToken);
        return e is null ? null : ClienteDataMapper.ToDataModel(e);
    }

    public async Task<List<ClienteDataModel>> ListarAsync(bool soloActivos, bool inactivosAlFinal, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Clientes.ListarAsync(soloActivos, inactivosAlFinal, cancellationToken);
        return list.Select(ClienteDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<ClienteDataModel>> BuscarPaginadoAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default)
    {
        var f = ToListFilter(filtro);
        var (items, total) = await _uow.Clientes.BuscarPaginadoAsync(f, cancellationToken);
        return new DataPagedResult<ClienteDataModel>
        {
            Items = items.Select(ClienteDataMapper.ToDataModel).ToList(),
            PageNumber = f.PageNumber,
            PageSize = f.PageSize,
            TotalRecords = total
        };
    }

    public Task<bool> ExisteCorreoCualquierEstadoAsync(string correo, int? excludeIdCliente, CancellationToken cancellationToken = default) =>
        _uow.Clientes.ExisteCorreoCualquierEstadoAsync(correo, excludeIdCliente, cancellationToken);

    public Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente, CancellationToken cancellationToken = default) =>
        _uow.Clientes.ExisteNumeroIdentificacionCualquierEstadoAsync(numeroIdentificacion, excludeIdCliente, cancellationToken);

    public async Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("ClienteDataService.CrearAsync: preparando entidad cliente");
        model.ClienteGuid = model.ClienteGuid == default ? Guid.NewGuid() : model.ClienteGuid;
        var entity = ClienteDataMapper.ToEntity(model);
        entity.Estado = ClienteEstados.Activo;
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? "API" : model.ServicioOrigen.Trim();
        _logger.LogInformation("ClienteDataService.CrearAsync: entidad cliente lista, antes de AddAsync");

        await _uow.Clientes.InsertarAsync(entity, cancellationToken);
        _logger.LogInformation("ClienteDataService.CrearAsync: después de AddAsync, antes de SaveChangesAsync");

        var rows = await _uow.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("ClienteDataService.CrearAsync: después de SaveChangesAsync ({Rows} filas afectadas)", rows);

        return ClienteDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Clientes.ObtenerParaActualizarAsync(model.IdCliente, cancellationToken)
            ?? throw new KeyNotFoundException($"Cliente {model.IdCliente} no encontrado.");
        entity.TipoIdentificacion = model.TipoIdentificacion.Trim();
        entity.NumeroIdentificacion = model.NumeroIdentificacion.Trim();
        entity.RazonSocial = string.IsNullOrWhiteSpace(model.RazonSocial) ? null : model.RazonSocial.Trim();
        entity.Nombres = model.Nombres.Trim();
        entity.Apellidos = string.IsNullOrWhiteSpace(model.Apellidos) ? null : model.Apellidos.Trim();
        entity.Correo = model.Correo.Trim();
        entity.Telefono = model.Telefono.Trim();
        entity.Direccion = model.Direccion.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? entity.ServicioOrigen : model.ServicioOrigen.Trim();
        entity.ModificacionIp = string.IsNullOrWhiteSpace(model.ModificacionIp) ? null : model.ModificacionIp.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idCliente, string modificadoPorUsuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Clientes.ObtenerParaActualizarAsync(idCliente, cancellationToken)
            ?? throw new KeyNotFoundException($"Cliente {idCliente} no encontrado.");
        entity.Estado = ClienteEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = null;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(modificadoPorUsuario) ? "SYSTEM" : modificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    private static ClienteListFilter ToListFilter(ClienteFiltroDataModel filtro) => new()
    {
        Parametro = filtro.Parametro,
        Nombres = filtro.Nombres,
        Apellidos = filtro.Apellidos,
        NumeroIdentificacion = filtro.NumeroIdentificacion,
        Correo = filtro.Correo,
        Estado = filtro.Estado,
        SoloActivos = filtro.SoloActivos,
        InactivosAlFinal = filtro.InactivosAlFinal,
        PageNumber = filtro.PageNumber,
        PageSize = filtro.PageSize
    };
}
