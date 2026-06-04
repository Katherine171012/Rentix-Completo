using Rentix.Catalogo.DataAccess.Entities;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.DataManagement.Mappers;

public static class ExtraDataMapper
{
    public static ExtraDataModel ToDataModel(ExtraEntity e) => new()
    {
        IdExtra = e.IdExtra,
        ExtraGuid = e.ExtraGuid,
        CodigoExtra = e.CodigoExtra,
        NombreExtra = e.NombreExtra,
        DescripcionExtra = e.DescripcionExtra,
        ValorFijo = e.ValorFijo,
        EstadoExtra = e.EstadoExtra,
        EsEliminado = e.EsEliminado,
        CreadoPorUsuario = e.CreadoPorUsuario,
        OrigenRegistro = e.OrigenRegistro,
        ModificadoPorUsuario = e.ModificadoPorUsuario
    };

    public static ExtraEntity ToEntity(ExtraDataModel m) => new()
    {
        IdExtra = m.IdExtra,
        ExtraGuid = m.ExtraGuid,
        CodigoExtra = m.CodigoExtra,
        NombreExtra = m.NombreExtra,
        DescripcionExtra = m.DescripcionExtra,
        ValorFijo = m.ValorFijo,
        EstadoExtra = m.EstadoExtra,
        EsEliminado = m.EsEliminado,
        CreadoPorUsuario = m.CreadoPorUsuario,
        OrigenRegistro = m.OrigenRegistro,
        ModificadoPorUsuario = m.ModificadoPorUsuario
    };
}
