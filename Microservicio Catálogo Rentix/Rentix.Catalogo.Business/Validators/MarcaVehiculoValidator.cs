using Rentix.Catalogo.Business.DTOs.MarcaVehiculo;

namespace Rentix.Catalogo.Business.Validators;

public static class MarcaVehiculoValidator
{
    private const int NombreMax = 100;
    private const int CodigoMax = 20;

    public static IReadOnlyCollection<string> ValidarCreacion(CrearMarcaVehiculoRequest request)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.CodigoMarca))
            errors.Add("El código de la marca es obligatorio.");
        else if (request.CodigoMarca.Trim().Length > CodigoMax)
            errors.Add($"El código no puede superar {CodigoMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.NombreMarca))
            errors.Add("El nombre de la marca es obligatorio.");
        else if (request.NombreMarca.Trim().Length > NombreMax)
            errors.Add($"El nombre de la marca no puede superar {NombreMax} caracteres.");
        return errors.AsReadOnly();
    }

    public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarMarcaVehiculoRequest request)
    {
        var errors = new List<string>();
        if (request.IdMarca <= 0)
            errors.Add("El ID de la marca no es válido.");
        if (string.IsNullOrWhiteSpace(request.CodigoMarca))
            errors.Add("El código de la marca es obligatorio.");
        else if (request.CodigoMarca.Trim().Length > CodigoMax)
            errors.Add($"El código no puede superar {CodigoMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.NombreMarca))
            errors.Add("El nombre de la marca es obligatorio.");
        else if (request.NombreMarca.Trim().Length > NombreMax)
            errors.Add($"El nombre de la marca no puede superar {NombreMax} caracteres.");
        return errors.AsReadOnly();
    }
}
