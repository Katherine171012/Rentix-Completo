namespace MicroservicioAutosDataManagement.Models
{
    public class ReservaFiltroDataModel
    {
        public int? IdCliente { get; set; }
        public int? IdVehiculo { get; set; }
        public string? Estado { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

        /// <summary>Filtro por vendedor (coincide con <c>res_creado_por_usuario</c>).</summary>
        public string? ResCreadoPorUsuario { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
