namespace MicroservicioAutosBusiness.DTOs.MarcaVehiculo
{
    public class MarcaVehiculoResponse
    {
        public int IdMarca { get; set; }

        public string NombreMarca { get; set; } = null!;

        public string EstadoMarca { get; set; } = null!;

        public bool EsEliminado { get; set; }
    }
}
