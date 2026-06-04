using Rentix.Localizaciones.DataAccess.Constants;
using Rentix.Localizaciones.DataAccess.Entities;
using Rentix.Localizaciones.DataManagement.Models;

namespace Rentix.Localizaciones.DataManagement.Mappers;

public static class PaisDataMapper
{
    public static PaisDataModel ToDataModel(PaisEntity entity) => new()
    {
        IdPais = entity.IdPais,
        PaisGuid = entity.PaisGuid,
        NombrePais = entity.NombrePais,
        EstadoPais = entity.EstadoPais,
        EsEliminado = entity.EsEliminado,
        FechaRegistroUtc = entity.FechaRegistroUtc,
        CreadoPorUsuario = entity.CreadoPorUsuario,
        FechaModificacionUtc = entity.FechaModificacionUtc,
        ModificadoPorUsuario = entity.ModificadoPorUsuario,
        RowVersion = entity.RowVersion,
        OrigenRegistro = entity.OrigenRegistro
    };

    public static PaisEntity ToEntity(PaisDataModel model) => new()
    {
        IdPais = model.IdPais,
        PaisGuid = model.PaisGuid,
        NombrePais = model.NombrePais,
        EstadoPais = string.IsNullOrWhiteSpace(model.EstadoPais) ? CatalogoEstados.Activo : model.EstadoPais,
        EsEliminado = model.EsEliminado,
        FechaRegistroUtc = model.FechaRegistroUtc,
        CreadoPorUsuario = model.CreadoPorUsuario,
        FechaModificacionUtc = model.FechaModificacionUtc,
        ModificadoPorUsuario = model.ModificadoPorUsuario,
        RowVersion = model.RowVersion,
        OrigenRegistro = model.OrigenRegistro
    };
}
