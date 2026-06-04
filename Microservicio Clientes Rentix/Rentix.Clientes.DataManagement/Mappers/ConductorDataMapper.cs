using Rentix.Clientes.DataAccess.Entities;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.DataManagement.Mappers;

public static class ConductorDataMapper
{
    public static ConductorDataModel ToDataModel(ConductorEntity e) => new()
    {
        IdConductor = e.IdConductor,
        ConductorGuid = e.ConductorGuid,
        CodigoConductor = e.CodigoConductor,
        TipoIdentificacion = e.TipoIdentificacion,
        NumeroIdentificacion = e.NumeroIdentificacion,
        ConNombre1 = e.ConNombre1,
        ConNombre2 = e.ConNombre2,
        ConApellido1 = e.ConApellido1,
        ConApellido2 = e.ConApellido2,
        NumeroLicencia = e.NumeroLicencia,
        FechaVencimientoLicencia = e.FechaVencimientoLicencia,
        EdadConductor = e.EdadConductor,
        ConTelefono = e.ConTelefono,
        ConCorreo = e.ConCorreo,
        EstadoConductor = e.EstadoConductor,
        EsEliminado = e.EsEliminado,
        OrigenRegistro = e.OrigenRegistro,
        MotivoInhabilitacion = e.MotivoInhabilitacion,
        CreadoPorUsuario = e.CreadoPorUsuario,
        ModificadoPorUsuario = e.ModificadoPorUsuario,
        FechaRegistroUtc = e.FechaRegistroUtc,
        FechaModificacionUtc = e.FechaModificacionUtc,
        FechaInhabilitacionUtc = e.FechaInhabilitacionUtc,
        RowVersion = e.RowVersion
    };

    public static ConductorEntity ToEntity(ConductorDataModel m) => new()
    {
        IdConductor = m.IdConductor,
        ConductorGuid = m.ConductorGuid,
        CodigoConductor = m.CodigoConductor.Trim().ToUpperInvariant(),
        TipoIdentificacion = m.TipoIdentificacion.Trim(),
        NumeroIdentificacion = m.NumeroIdentificacion.Trim(),
        ConNombre1 = m.ConNombre1.Trim(),
        ConNombre2 = string.IsNullOrWhiteSpace(m.ConNombre2) ? null : m.ConNombre2.Trim(),
        ConApellido1 = m.ConApellido1.Trim(),
        ConApellido2 = string.IsNullOrWhiteSpace(m.ConApellido2) ? null : m.ConApellido2.Trim(),
        NumeroLicencia = m.NumeroLicencia.Trim(),
        FechaVencimientoLicencia = m.FechaVencimientoLicencia,
        EdadConductor = m.EdadConductor,
        ConTelefono = m.ConTelefono.Trim(),
        ConCorreo = m.ConCorreo.Trim(),
        EstadoConductor = m.EstadoConductor,
        OrigenRegistro = m.OrigenRegistro.Trim(),
        MotivoInhabilitacion = string.IsNullOrWhiteSpace(m.MotivoInhabilitacion) ? null : m.MotivoInhabilitacion.Trim()
    };
}
