namespace MicroservicioAutosBusiness.DTOs.Pais
{
    public class PaisResponse
    {
        public int IdPais { get; set; }

        public string NombrePais { get; set; } = null!;

        public string EstadoPais { get; set; } = null!;

        public bool EsEliminado { get; set; }
    }
}
