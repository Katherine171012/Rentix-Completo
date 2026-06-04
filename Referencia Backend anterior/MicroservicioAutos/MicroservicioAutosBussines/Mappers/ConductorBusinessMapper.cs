using MicroservicioAutosBusiness.DTOs.Conductor;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosBusiness.Mappers
{
    public static class ConductorBusinessMapper
    {
        public static ConductorResponse ToResponse(this ConductorDataModel model, IReadOnlyList<string>? advertencias = null)
        {
            return new ConductorResponse
            {
                IdConductor = model.IdConductor,
                ConductorGuid = model.ConductorGuid,
                CodigoConductor = model.CodigoConductor,
                TipoIdentificacion = model.TipoIdentificacion,
                NumeroIdentificacion = model.NumeroIdentificacion,
                ConNombre1 = model.ConNombre1,
                ConNombre2 = model.ConNombre2,
                ConApellido1 = model.ConApellido1,
                ConApellido2 = model.ConApellido2,
                NumeroLicencia = model.NumeroLicencia,
                FechaVencimientoLicencia = model.FechaVencimientoLicencia,
                EdadConductor = model.EdadConductor,
                ConTelefono = model.ConTelefono,
                ConCorreo = model.ConCorreo,
                EstadoConductor = model.EstadoConductor,
                EsEliminado = model.EsEliminado,
                Advertencias = advertencias ?? Array.Empty<string>(),
                FechaRegistroUtc = model.FechaRegistroUtc
            };
        }

        public static ConductorDataModel ToDataModel(this CrearConductorRequest request)
        {
            return new ConductorDataModel
            {
                TipoIdentificacion = request.TipoIdentificacion,
                NumeroIdentificacion = request.NumeroIdentificacion,
                ConNombre1 = request.ConNombre1,
                ConNombre2 = request.ConNombre2,
                ConApellido1 = request.ConApellido1,
                ConApellido2 = request.ConApellido2,
                NumeroLicencia = request.NumeroLicencia,
                FechaVencimientoLicencia = request.FechaVencimientoLicencia,
                EdadConductor = request.EdadConductor,
                ConTelefono = request.ConTelefono,
                ConCorreo = request.ConCorreo,
                CreadoPorUsuario = request.CreadoPorUsuario,
                OrigenRegistro = request.OrigenRegistro
            };
        }

        public static ConductorDataModel ToDataModel(this ActualizarConductorRequest request)
        {
            return new ConductorDataModel
            {
                IdConductor = request.IdConductor,
                ConNombre1 = request.ConNombre1,
                ConNombre2 = request.ConNombre2,
                ConApellido1 = request.ConApellido1,
                ConApellido2 = request.ConApellido2,
                NumeroLicencia = request.NumeroLicencia.Trim().ToUpperInvariant(),
                FechaVencimientoLicencia = request.FechaVencimientoLicencia,
                EdadConductor = request.EdadConductor,
                ConTelefono = request.ConTelefono,
                ConCorreo = request.ConCorreo,
                EstadoConductor = request.EstadoConductor,
                ModificadoPorUsuario = request.ModificadoPorUsuario
            };
        }

        public static ConductorFiltroDataModel ToDataModel(this ConductorFiltroRequest request)
        {
            return new ConductorFiltroDataModel
            {
                Parametro = request.Parametro,
                Nombre = request.Nombre,
                TipoIdentificacion = request.TipoIdentificacion,
                NumeroIdentificacion = request.NumeroIdentificacion,
                NumeroLicencia = request.NumeroLicencia,
                EstadoConductor = request.EstadoConductor,
                SoloActivos = request.SoloActivos,
                InactivosAlFinal = request.InactivosAlFinal,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
