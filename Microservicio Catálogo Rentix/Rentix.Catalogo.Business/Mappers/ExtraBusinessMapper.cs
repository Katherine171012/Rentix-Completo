using Rentix.Catalogo.Business.DTOs.Extra;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.Business.Mappers;

public static class ExtraBusinessMapper
{
    public static ExtraResponse ToResponse(this ExtraDataModel m) => new()
    {
        IdExtra = m.IdExtra,
        CodigoExtra = m.CodigoExtra,
        NombreExtra = m.NombreExtra,
        DescripcionExtra = m.DescripcionExtra,
        ValorFijo = m.ValorFijo,
        EstadoExtra = m.EstadoExtra,
        EsEliminado = m.EsEliminado
    };

    public static ExtraDataModel ToDataModel(this CrearExtraRequest r) => new()
    {
        CodigoExtra = r.CodigoExtra.Trim().ToUpperInvariant(),
        NombreExtra = r.NombreExtra.Trim(),
        DescripcionExtra = r.DescripcionExtra.Trim(),
        ValorFijo = r.ValorFijo,
        CreadoPorUsuario = r.CreadoPorUsuario.Trim(),
        OrigenRegistro = r.OrigenRegistro.Trim(),
        EstadoExtra = string.Empty,
        EsEliminado = false
    };

    public static ExtraDataModel ToDataModel(this ActualizarExtraRequest r) => new()
    {
        IdExtra = r.IdExtra,
        NombreExtra = r.NombreExtra.Trim(),
        DescripcionExtra = r.DescripcionExtra.Trim(),
        ValorFijo = r.ValorFijo,
        ModificadoPorUsuario = r.ModificadoPorUsuario,
        CodigoExtra = string.Empty,
        CreadoPorUsuario = string.Empty,
        OrigenRegistro = string.Empty,
        EstadoExtra = string.Empty,
        EsEliminado = false
    };
}
