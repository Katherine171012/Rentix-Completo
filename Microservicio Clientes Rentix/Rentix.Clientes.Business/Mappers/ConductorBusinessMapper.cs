using Rentix.Clientes.Business.DTOs.Conductor;
using Rentix.Clientes.DataManagement.Models;

namespace Rentix.Clientes.Business.Mappers;

public static class ConductorBusinessMapper
{
    public static ConductorResponse ToResponse(ConductorDataModel m, IReadOnlyList<string>? advertencias = null) => new()
    {
        IdConductor = m.IdConductor,
        ConductorGuid = m.ConductorGuid,
        CodigoConductor = m.CodigoConductor,
        TipoIdentificacion = m.TipoIdentificacion,
        NumeroIdentificacion = m.NumeroIdentificacion,
        ConNombre1 = m.ConNombre1,
        ConNombre2 = m.ConNombre2,
        ConApellido1 = m.ConApellido1,
        ConApellido2 = m.ConApellido2,
        NumeroLicencia = m.NumeroLicencia,
        FechaVencimientoLicencia = m.FechaVencimientoLicencia,
        EdadConductor = m.EdadConductor,
        ConTelefono = m.ConTelefono,
        ConCorreo = m.ConCorreo,
        EstadoConductor = m.EstadoConductor,
        EsEliminado = m.EsEliminado,
        OrigenRegistro = m.OrigenRegistro,
        MotivoInhabilitacion = m.MotivoInhabilitacion,
        CreadoPorUsuario = m.CreadoPorUsuario ?? string.Empty,
        ModificadoPorUsuario = m.ModificadoPorUsuario,
        FechaRegistroUtc = m.FechaRegistroUtc,
        FechaModificacionUtc = m.FechaModificacionUtc,
        FechaInhabilitacionUtc = m.FechaInhabilitacionUtc,
        RowVersion = m.RowVersion,
        Advertencias = advertencias ?? Array.Empty<string>()
    };

    public static ConductorDataModel ToDataModel(CrearConductorRequest r) => new()
    {
        CodigoConductor = r.CodigoConductor?.Trim() ?? string.Empty,
        TipoIdentificacion = r.TipoIdentificacion,
        NumeroIdentificacion = r.NumeroIdentificacion,
        ConNombre1 = r.ConNombre1,
        ConNombre2 = r.ConNombre2,
        ConApellido1 = r.ConApellido1,
        ConApellido2 = r.ConApellido2,
        NumeroLicencia = r.NumeroLicencia,
        FechaVencimientoLicencia = r.FechaVencimientoLicencia,
        EdadConductor = r.EdadConductor,
        ConTelefono = r.ConTelefono,
        ConCorreo = r.ConCorreo,
        OrigenRegistro = string.IsNullOrWhiteSpace(r.OrigenRegistro) ? "API" : r.OrigenRegistro,
        CreadoPorUsuario = r.CreadoPorUsuario,
        EstadoConductor = string.Empty
    };

    public static ConductorDataModel ToDataModel(ActualizarConductorRequest r) => new()
    {
        IdConductor = r.IdConductor,
        ConNombre1 = r.ConNombre1,
        ConNombre2 = r.ConNombre2,
        ConApellido1 = r.ConApellido1,
        ConApellido2 = r.ConApellido2,
        NumeroLicencia = r.NumeroLicencia.Trim().ToUpperInvariant(),
        FechaVencimientoLicencia = r.FechaVencimientoLicencia,
        EdadConductor = r.EdadConductor,
        ConTelefono = r.ConTelefono,
        ConCorreo = r.ConCorreo,
        EstadoConductor = r.EstadoConductor.Trim(),
        ModificadoPorUsuario = r.ModificadoPorUsuario
    };

    public static ConductorFiltroDataModel ToFiltroDataModel(ConductorFiltroRequest r) => new()
    {
        Parametro = r.Parametro,
        Nombre = r.Nombre,
        TipoIdentificacion = r.TipoIdentificacion,
        NumeroIdentificacion = r.NumeroIdentificacion,
        NumeroLicencia = r.NumeroLicencia,
        EstadoConductor = r.EstadoConductor,
        SoloActivos = r.SoloActivos,
        InactivosAlFinal = r.InactivosAlFinal,
        PageNumber = r.PageNumber,
        PageSize = r.PageSize
    };
}
