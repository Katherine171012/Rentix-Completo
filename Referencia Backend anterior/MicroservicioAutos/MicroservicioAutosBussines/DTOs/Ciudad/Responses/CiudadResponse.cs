namespace MicroservicioAutosBusiness.DTOs.Ciudad
{
    public class CiudadResponse
    {
        public int IdCiudad { get; set; }

        public string NombreCiudad { get; set; } = null!;

        public int IdPais { get; set; }

        public string? NombrePais { get; set; }

        public string EstadoCiudad { get; set; } = null!;

        public bool EsEliminado { get; set; }
    }
}
