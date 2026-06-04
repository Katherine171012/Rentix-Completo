namespace MicroservicioAutosBusiness.DTOs.Extra
{
    public class CrearExtraRequest
    {
        public string CodigoExtra { get; set; } = null!;
        public string NombreExtra { get; set; } = null!;
        public string DescripcionExtra { get; set; } = null!;
        public decimal ValorFijo { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
        public string OrigenRegistro { get; set; } = null!;
    }
}

