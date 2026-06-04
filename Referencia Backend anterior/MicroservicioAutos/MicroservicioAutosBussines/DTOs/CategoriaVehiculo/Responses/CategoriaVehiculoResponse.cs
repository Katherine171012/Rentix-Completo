namespace MicroservicioAutosBusiness.DTOs.CategoriaVehiculo
{
    public class CategoriaVehiculoResponse
    {
        public int IdCategoria { get; set; }
        public string NombreCategoria { get; set; } = null!;

        public string? DescripcionCategoria { get; set; }

        public string EstadoCategoria { get; set; } = null!;

        public bool EsEliminado { get; set; }
    }
}

