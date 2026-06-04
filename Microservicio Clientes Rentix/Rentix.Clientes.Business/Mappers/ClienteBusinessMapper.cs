using Rentix.Clientes.Business.DTOs.Cliente;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.Business.Mappers;

public static class ClienteBusinessMapper
{
    public static ClienteResponse ToResponse(ClienteDataModel m, IReadOnlyList<string>? advertencias = null) => new()
    {
        IdCliente = m.IdCliente,
        ClienteGuid = m.ClienteGuid,
        TipoIdentificacion = m.TipoIdentificacion,
        NumeroIdentificacion = m.NumeroIdentificacion,
        RazonSocial = m.RazonSocial,
        Nombres = m.Nombres,
        Apellidos = m.Apellidos,
        Correo = m.Correo,
        Telefono = m.Telefono,
        Direccion = m.Direccion,
        Estado = m.Estado,
        EsEliminado = m.EsEliminado,
        ServicioOrigen = m.ServicioOrigen,
        ModificacionIp = m.ModificacionIp,
        MotivoInhabilitacion = m.MotivoInhabilitacion,
        CreadoPorUsuario = m.CreadoPorUsuario ?? string.Empty,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaRegistroUtc = m.FechaRegistroUtc,
        FechaModificacionUtc = m.FechaModificacionUtc,
        FechaInhabilitacionUtc = m.FechaInhabilitacionUtc,
        RowVersion = m.RowVersion,
        Advertencias = advertencias ?? Array.Empty<string>()
    };

    public static ClienteDataModel ToDataModel(CrearClienteRequest r) => new()
    {
        TipoIdentificacion = r.TipoIdentificacion,
        NumeroIdentificacion = r.NumeroIdentificacion,
        RazonSocial = r.RazonSocial,
        Nombres = r.Nombres,
        Apellidos = r.Apellidos,
        Correo = r.Correo,
        Telefono = r.Telefono,
        Direccion = r.Direccion,
        ServicioOrigen = r.ServicioOrigen,
        Estado = string.Empty
    };

    public static ClienteDataModel ToDataModel(ActualizarClienteRequest r) => new()
    {
        IdCliente = r.IdCliente,
        TipoIdentificacion = r.TipoIdentificacion,
        NumeroIdentificacion = r.NumeroIdentificacion,
        RazonSocial = r.RazonSocial,
        Nombres = r.Nombres,
        Apellidos = r.Apellidos,
        Correo = r.Correo,
        Telefono = r.Telefono,
        Direccion = r.Direccion,
        ServicioOrigen = r.ServicioOrigen,
        ModificacionIp = r.ModificacionIp,
        Estado = string.Empty
    };

    public static ClienteFiltroDataModel ToFiltroDataModel(ClienteFiltroRequest r) => new()
    {
        Parametro = r.Parametro,
        Nombres = r.Nombres,
        Apellidos = r.Apellidos,
        NumeroIdentificacion = r.NumeroIdentificacion,
        Correo = r.Correo,
        Estado = r.Estado,
        SoloActivos = r.SoloActivos,
        InactivosAlFinal = r.InactivosAlFinal,
        PageNumber = r.PageNumber,
        PageSize = r.PageSize
    };
}
