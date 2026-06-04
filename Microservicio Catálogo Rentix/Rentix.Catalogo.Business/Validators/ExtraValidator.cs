using Rentix.Catalogo.Business.DTOs.Extra;

namespace Rentix.Catalogo.Business.Validators;

public static class ExtraValidator
{
    private const int NombreMax = 100;
    private const int CodigoMax = 20;
    private const int DescMax = 250;

    public static IReadOnlyCollection<string> ValidarCreacion(CrearExtraRequest request)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(request.CodigoExtra))
            errors.Add("El código del extra es obligatorio.");
        else if (request.CodigoExtra.Trim().Length > CodigoMax)
            errors.Add($"El código no puede superar {CodigoMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.NombreExtra))
            errors.Add("El nombre del extra es obligatorio.");
        else if (request.NombreExtra.Trim().Length > NombreMax)
            errors.Add($"El nombre no puede superar {NombreMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.DescripcionExtra))
            errors.Add("La descripción del extra es obligatoria.");
        else if (request.DescripcionExtra.Trim().Length > DescMax)
            errors.Add($"La descripción no puede superar {DescMax} caracteres.");
        if (request.ValorFijo <= 0)
            errors.Add("El valor fijo debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.CreadoPorUsuario))
            errors.Add("El usuario creador es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.OrigenRegistro))
            errors.Add("El origen de registro es obligatorio.");
        return errors.AsReadOnly();
    }

    public static IReadOnlyCollection<string> ValidarActualizacion(ActualizarExtraRequest request)
    {
        var errors = new List<string>();
        if (request.IdExtra <= 0)
            errors.Add("El ID del extra no es válido.");
        if (string.IsNullOrWhiteSpace(request.NombreExtra))
            errors.Add("El nombre del extra es obligatorio.");
        else if (request.NombreExtra.Trim().Length > NombreMax)
            errors.Add($"El nombre no puede superar {NombreMax} caracteres.");
        if (string.IsNullOrWhiteSpace(request.DescripcionExtra))
            errors.Add("La descripción del extra es obligatoria.");
        else if (request.DescripcionExtra.Trim().Length > DescMax)
            errors.Add($"La descripción no puede superar {DescMax} caracteres.");
        if (request.ValorFijo <= 0)
            errors.Add("El valor fijo debe ser mayor a cero.");
        return errors.AsReadOnly();
    }
}
