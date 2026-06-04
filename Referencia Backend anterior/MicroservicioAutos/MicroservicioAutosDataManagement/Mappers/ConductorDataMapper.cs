using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Mappers
{
    public static class ConductorDataMapper
    {
        public static ConductorDataModel ToDataModel(ConductorEntity entity) => new()
        {
            IdConductor = entity.IdConductor,
            ConductorGuid = entity.ConductorGuid,
            CodigoConductor = entity.CodigoConductor,
            TipoIdentificacion = entity.TipoIdentificacion,
            NumeroIdentificacion = entity.NumeroIdentificacion,
            ConNombre1 = entity.ConNombre1,
            ConNombre2 = entity.ConNombre2,
            ConApellido1 = entity.ConApellido1,
            ConApellido2 = entity.ConApellido2,
            NumeroLicencia = entity.NumeroLicencia,
            FechaVencimientoLicencia = entity.FechaVencimientoLicencia,
            EdadConductor = entity.EdadConductor,
            ConTelefono = entity.ConTelefono,
            ConCorreo = entity.ConCorreo,
            EstadoConductor = entity.EstadoConductor,
            EsEliminado = entity.EsEliminado,
            FechaRegistroUtc = entity.FechaRegistroUtc,
            CreadoPorUsuario = entity.CreadoPorUsuario,
            ModificadoPorUsuario = entity.ModificadoPorUsuario,
            FechaModificacionUtc = entity.FechaModificacionUtc,
            OrigenRegistro = entity.OrigenRegistro
        };

        public static ConductorEntity ToEntity(ConductorDataModel model) => new()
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
            FechaRegistroUtc = model.FechaRegistroUtc,
            CreadoPorUsuario = model.CreadoPorUsuario,
            ModificadoPorUsuario = model.ModificadoPorUsuario,
            FechaModificacionUtc = model.FechaModificacionUtc,
            OrigenRegistro = model.OrigenRegistro
        };
    }
}
