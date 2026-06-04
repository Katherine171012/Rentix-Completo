using Rentix.Catalogo.Business.DTOs.MarcaVehiculo;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.Business.Mappers;

public static class MarcaVehiculoBusinessMapper
{
    public static MarcaVehiculoResponse ToResponse(this MarcaVehiculoDataModel m) => new()
    {
        IdMarca = m.IdMarca,
        CodigoMarca = m.CodigoMarca,
        NombreMarca = m.NombreMarca,
        DescripcionMarca = m.DescripcionMarca,
        EstadoMarca = m.EstadoMarca,
        EsEliminado = m.EsEliminado
    };

    public static MarcaVehiculoDataModel ToDataModel(this CrearMarcaVehiculoRequest r) => new()
    {
        CodigoMarca = r.CodigoMarca.Trim().ToUpperInvariant(),
        NombreMarca = r.NombreMarca.Trim(),
        DescripcionMarca = string.IsNullOrWhiteSpace(r.DescripcionMarca) ? null : r.DescripcionMarca.Trim(),
        CreadoPorUsuario = string.IsNullOrWhiteSpace(r.CreadoPorUsuario) ? "SYSTEM" : r.CreadoPorUsuario.Trim(),
        OrigenRegistro = string.IsNullOrWhiteSpace(r.OrigenRegistro) ? "API" : r.OrigenRegistro.Trim(),
        EstadoMarca = string.Empty,
        EsEliminado = false
    };

    public static MarcaVehiculoDataModel ToDataModel(this ActualizarMarcaVehiculoRequest r) => new()
    {
        IdMarca = r.IdMarca,
        CodigoMarca = r.CodigoMarca.Trim().ToUpperInvariant(),
        NombreMarca = r.NombreMarca.Trim(),
        DescripcionMarca = string.IsNullOrWhiteSpace(r.DescripcionMarca) ? null : r.DescripcionMarca.Trim(),
        ModificadoPorUsuario = r.ModificadoPorUsuario,
        EstadoMarca = string.Empty,
        EsEliminado = false,
        CreadoPorUsuario = string.Empty,
        OrigenRegistro = string.Empty
    };
}
