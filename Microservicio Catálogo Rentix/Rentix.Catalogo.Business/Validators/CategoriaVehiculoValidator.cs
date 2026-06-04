using Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;

namespace Rentix.Catalogo.Business.Validators;

public static class CategoriaVehiculoValidator
{
    private const int NombreMax = 100;
    private const int CodigoMax = 20;

    public static IReadOnlyCollection<string> ValidarCreacion(CrearCategoriaVehiculoRequest request)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.CodigoCategoria))
            errors.Add("El código de la categoría es obligatorio.");
        else if (request.CodigoCategoria.Trim().Length > CodigoMax)
            errors.Add($"El código no puede superar {CodigoMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.NombreCategoria))
            errors.Add("El nombre de la categoría es obligatorio.");
        else if (request.NombreCategoria.Trim().Length > NombreMax)
            errors.Add($"El nombre de la categoría no puede superar {NombreMax} caracteres.");
        return errors.AsReadOnly();
    }

    public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarCategoriaVehiculoRequest request)
    {
        var errors = new List<string>();
        if (request.IdCategoria <= 0)
            errors.Add("El ID de la categoría no es válido.");
        if (string.IsNullOrWhiteSpace(request.CodigoCategoria))
            errors.Add("El código de la categoría es obligatorio.");
        else if (request.CodigoCategoria.Trim().Length > CodigoMax)
            errors.Add($"El código no puede superar {CodigoMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.NombreCategoria))
            errors.Add("El nombre de la categoría es obligatorio.");
        else if (request.NombreCategoria.Trim().Length > NombreMax)
            errors.Add($"El nombre de la categoría no puede superar {NombreMax} caracteres.");
        return errors.AsReadOnly();
    }
}
