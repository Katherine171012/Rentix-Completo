using Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;
using Rentix.Catalogo.DataManagement.Models;

namespace Rentix.Catalogo.Business.Mappers;

public static class CategoriaVehiculoBusinessMapper
{
    public static CategoriaVehiculoResponse ToResponse(this CategoriaVehiculoDataModel m) => new()
    {
        IdCategoria = m.IdCategoria,
        CodigoCategoria = m.CodigoCategoria,
        NombreCategoria = m.NombreCategoria,
        DescripcionCategoria = m.DescripcionCategoria,
        EstadoCategoria = m.EstadoCategoria,
        EsEliminado = m.EsEliminado
    };

    public static CategoriaVehiculoDataModel ToDataModel(this CrearCategoriaVehiculoRequest r) => new()
    {
        CodigoCategoria = r.CodigoCategoria.Trim().ToUpperInvariant(),
        NombreCategoria = r.NombreCategoria.Trim(),
        DescripcionCategoria = string.IsNullOrWhiteSpace(r.DescripcionCategoria) ? null : r.DescripcionCategoria.Trim(),
        CreadoPorUsuario = string.IsNullOrWhiteSpace(r.CreadoPorUsuario) ? "SYSTEM" : r.CreadoPorUsuario.Trim(),
        OrigenRegistro = string.IsNullOrWhiteSpace(r.OrigenRegistro) ? "API" : r.OrigenRegistro.Trim(),
        EstadoCategoria = string.Empty,
        EsEliminado = false
    };

    public static CategoriaVehiculoDataModel ToDataModel(this ActualizarCategoriaVehiculoRequest r) => new()
    {
        IdCategoria = r.IdCategoria,
        CodigoCategoria = r.CodigoCategoria.Trim().ToUpperInvariant(),
        NombreCategoria = r.NombreCategoria.Trim(),
        DescripcionCategoria = string.IsNullOrWhiteSpace(r.DescripcionCategoria) ? null : r.DescripcionCategoria.Trim(),
        ModificadoPorUsuario = r.ModificadoPorUsuario,
        EstadoCategoria = string.Empty,
        EsEliminado = false,
        CreadoPorUsuario = string.Empty,
        OrigenRegistro = string.Empty
    };
}
