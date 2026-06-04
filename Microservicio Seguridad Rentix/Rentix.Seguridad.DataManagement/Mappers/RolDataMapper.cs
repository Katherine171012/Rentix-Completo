using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Mappers;

public static class RolDataMapper
{
    public static RolDataModel ToDataModel(RolEntity e) => new()
    {
        IdRol = e.IdRol,
        RolGuid = e.RolGuid,
        NombreRol = e.NombreRol,
        DescripcionRol = e.DescripcionRol,
        EstadoRol = e.EstadoRol,
        EsEliminado = e.EsEliminado,
        Activo = e.Activo,
        FechaRegistroUtc = e.FechaRegistroUtc,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaModificacionUtc = e.FechaModificacionUtc,
        RowVersion = e.RowVersion
    };

    public static RolEntity ToEntity(RolDataModel m) => new()
    {
        IdRol = m.IdRol,
        RolGuid = m.RolGuid,
        NombreRol = m.NombreRol,
        DescripcionRol = m.DescripcionRol,
        EstadoRol = m.EstadoRol,
        EsEliminado = m.EsEliminado,
        Activo = m.Activo,
        FechaRegistroUtc = m.FechaRegistroUtc,
        CreadoPorUsuario = m.CreadoPorUsuario,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaModificacionUtc = m.FechaModificacionUtc,
        RowVersion = m.RowVersion
    };
}
