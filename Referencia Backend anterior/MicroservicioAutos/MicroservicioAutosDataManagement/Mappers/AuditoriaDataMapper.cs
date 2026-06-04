using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class AuditoriaDataMapper
    {
        public static AuditoriaDataModel ToDataModel(AuditoriaEntity entity) => new()
        {
            IdAuditoria = entity.IdAuditoria,
            AuditoriaGuid = entity.AuditoriaGuid,
            TablaAfectada = entity.TablaAfectada,
            Operacion = entity.Operacion,
            IdRegistroAfectado = entity.IdRegistroAfectado,
            DatosAnteriores = entity.DatosAnteriores,
            DatosNuevos = entity.DatosNuevos,
            UsuarioEjecutor = entity.UsuarioEjecutor,
            IpOrigen = entity.IpOrigen,
            FechaEventoUtc = entity.FechaEventoUtc,
            Activo = entity.Activo
        };

        public static AuditoriaEntity ToEntity(AuditoriaDataModel model) => new()
        {
            IdAuditoria = model.IdAuditoria,
            AuditoriaGuid = model.AuditoriaGuid,
            TablaAfectada = model.TablaAfectada,
            Operacion = model.Operacion,
            IdRegistroAfectado = model.IdRegistroAfectado,
            DatosAnteriores = model.DatosAnteriores,
            DatosNuevos = model.DatosNuevos,
            UsuarioEjecutor = model.UsuarioEjecutor,
            IpOrigen = model.IpOrigen,
            FechaEventoUtc = model.FechaEventoUtc,
            Activo = model.Activo
        };
    }
}
