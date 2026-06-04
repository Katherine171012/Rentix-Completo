using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.DataManagement.Mappers;

public static class ClienteDataMapper
{
    public static ClienteDataModel ToDataModel(ClienteEntity e) => new()
    {
        IdCliente = e.IdCliente,
        ClienteGuid = e.ClienteGuid,
        TipoIdentificacion = e.TipoIdentificacion,
        NumeroIdentificacion = e.NumeroIdentificacion,
        RazonSocial = e.RazonSocial,
        Nombres = e.Nombres,
        Apellidos = e.Apellidos,
        Correo = e.Correo,
        Telefono = e.Telefono,
        Direccion = e.Direccion,
        Estado = e.Estado,
        EsEliminado = e.EsEliminado,
        ServicioOrigen = e.ServicioOrigen,
        ModificacionIp = e.ModificacionIp,
        MotivoInhabilitacion = e.MotivoInhabilitacion,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaRegistroUtc = e.FechaRegistroUtc,
        FechaModificacionUtc = e.FechaModificacionUtc,
        FechaInhabilitacionUtc = e.FechaInhabilitacionUtc,
        RowVersion = e.RowVersion
    };

    public static ClienteEntity ToEntity(ClienteDataModel m) => new()
    {
        IdCliente = m.IdCliente,
        ClienteGuid = m.ClienteGuid,
        TipoIdentificacion = m.TipoIdentificacion.Trim(),
        NumeroIdentificacion = m.NumeroIdentificacion.Trim(),
        RazonSocial = string.IsNullOrWhiteSpace(m.RazonSocial) ? null : m.RazonSocial.Trim(),
        Nombres = m.Nombres.Trim(),
        Apellidos = string.IsNullOrWhiteSpace(m.Apellidos) ? null : m.Apellidos.Trim(),
        Correo = m.Correo.Trim(),
        Telefono = m.Telefono.Trim(),
        Direccion = m.Direccion.Trim(),
        Estado = m.Estado,
        ServicioOrigen = m.ServicioOrigen.Trim(),
        ModificacionIp = string.IsNullOrWhiteSpace(m.ModificacionIp) ? null : m.ModificacionIp.Trim(),
        MotivoInhabilitacion = string.IsNullOrWhiteSpace(m.MotivoInhabilitacion) ? null : m.MotivoInhabilitacion.Trim()
    };
}
