using Rentix.Seguridad.DataAccess.Entities;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Mappers;

public static class AuditoriaDataMapper
{
    public static AuditoriaDataModel ToDataModel(AuditoriaEntity e) => new()
    {
        IdAuditoria = e.IdAuditoria,
        AuditoriaGuid = e.AuditoriaGuid,
        TablaAfectada = e.TablaAfectada,
        Operacion = e.Operacion,
        IdRegistroAfectado = e.IdRegistroAfectado,
        DatosAnteriores = e.DatosAnteriores,
        DatosNuevos = e.DatosNuevos,
        UsuarioEjecutor = e.UsuarioEjecutor,
        IpOrigen = e.IpOrigen,
        FechaEventoUtc = e.FechaEventoUtc,
        Activo = e.Activo,
        RowVersion = e.RowVersion
    };

    public static AuditoriaEntity ToEntity(AuditoriaDataModel m) => new()
    {
        IdAuditoria = m.IdAuditoria,
        AuditoriaGuid = m.AuditoriaGuid,
        TablaAfectada = m.TablaAfectada,
        Operacion = m.Operacion,
        IdRegistroAfectado = m.IdRegistroAfectado,
        DatosAnteriores = m.DatosAnteriores,
        DatosNuevos = m.DatosNuevos,
        UsuarioEjecutor = m.UsuarioEjecutor,
        IpOrigen = m.IpOrigen,
        FechaEventoUtc = m.FechaEventoUtc,
        Activo = m.Activo,
        RowVersion = m.RowVersion
    };
}
