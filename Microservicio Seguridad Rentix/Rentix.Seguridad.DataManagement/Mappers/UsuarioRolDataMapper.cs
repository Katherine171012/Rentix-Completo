using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Mappers;

public static class UsuarioRolDataMapper
{
    public static UsuarioRolDataModel ToDataModel(UsuarioRolEntity e) => new()
    {
        IdUsuarioRol = e.IdUsuarioRol,
        IdUsuario = e.IdUsuario,
        IdRol = e.IdRol,
        NombreRol = e.Rol?.NombreRol,
        EstadoUsuarioRol = e.EstadoUsuarioRol,
        EsEliminado = e.EsEliminado,
        Activo = e.Activo,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        RowVersion = e.RowVersion
    };

    public static UsuarioRolEntity ToEntity(UsuarioRolDataModel m) => new()
    {
        IdUsuarioRol = m.IdUsuarioRol,
        IdUsuario = m.IdUsuario,
        IdRol = m.IdRol,
        EstadoUsuarioRol = m.EstadoUsuarioRol,
        EsEliminado = m.EsEliminado,
        Activo = m.Activo,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        RowVersion = m.RowVersion
    };
}
