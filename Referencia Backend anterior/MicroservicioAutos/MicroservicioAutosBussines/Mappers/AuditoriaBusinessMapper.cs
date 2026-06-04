using MicroservicioAutosBusiness.DTOs.Auditoria;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class AuditoriaBusinessMapper
    {
        public static AuditoriaResponse ToResponse(this AuditoriaDataModel model)
        {
            return new AuditoriaResponse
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
                FechaEventoUtc = model.FechaEventoUtc
            };
        }

        public static AuditoriaFiltroDataModel ToDataModel(this AuditoriaFiltroRequest request)
        {
            return new AuditoriaFiltroDataModel
            {
                TablaAfectada = request.TablaAfectada,
                Operacion = request.Operacion,
                UsuarioEjecutor = request.UsuarioEjecutor,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
