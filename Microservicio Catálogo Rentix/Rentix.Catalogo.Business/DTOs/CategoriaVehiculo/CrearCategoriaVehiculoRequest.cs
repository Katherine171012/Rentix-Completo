namespace Rentix.Catalogo.Business.DTOs.CategoriaVehiculo;

public class CrearCategoriaVehiculoRequest
{
    public string CodigoCategoria { get; set; } = null!;
    public string NombreCategoria { get; set; } = null!;
    public string? DescripcionCategoria { get; set; }
    public string? CreadoPorUsuario { get; set; }
    public string? OrigenRegistro { get; set; }
}
