namespace MicroservicioAutosDataAccess.Common
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();

        public int TotalRegistros { get; set; }

        public int PaginaActual { get; set; }

        public int TamanoPagina { get; set; }

        public int TotalPaginas
            => (int)Math.Ceiling((double)TotalRegistros / TamanoPagina);
    }
}
