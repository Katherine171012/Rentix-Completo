using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Mappers;

public static class UsuarioDataMapper
{
    public static UsuarioDataModel ToDataModel(UsuarioAppEntity e) => new()
    {
        IdUsuario = e.IdUsuario,
        IdCliente = e.IdCliente,
        UsuarioGuid = e.UsuarioGuid,
        Username = e.Username,
        Correo = e.Correo,
        PasswordHash = e.PasswordHash,
        PasswordSalt = e.PasswordSalt,
        EstadoUsuario = e.EstadoUsuario,
        EsEliminado = e.EsEliminado,
        Activo = e.Activo,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        RowVersion = e.RowVersion
    };

    public static UsuarioAppEntity ToEntity(UsuarioDataModel m) => new()
    {
        IdUsuario = m.IdUsuario,
        IdCliente = m.IdCliente,
        UsuarioGuid = m.UsuarioGuid,
        Username = m.Username,
        Correo = m.Correo,
        PasswordHash = m.PasswordHash,
        PasswordSalt = m.PasswordSalt,
        EstadoUsuario = m.EstadoUsuario,
        EsEliminado = m.EsEliminado,
        Activo = m.Activo,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        RowVersion = m.RowVersion
    };
}
