using MicroservicioAutosDataAccess.Common;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Queries
{
    public class MicroservicioAutosQueryRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public MicroservicioAutosQueryRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ═══════════════════════════════════════════════════
        // VEHÍCULOS
        // ═══════════════════════════════════════════════════

        public async Task<PagedResult<VehiculoEntity>> ConsultarVehiculosPaginadoAsync(
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Vehiculos
                .Include(v => v.Marca)
                .Include(v => v.Categoria)
                .Include(v => v.Localizacion)
                .OrderBy(v => v.ModeloVehiculo)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<VehiculoEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        public async Task<PagedResult<VehiculoEntity>> ConsultarVehiculosPorParametroAsync(
            string? parametro,
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Vehiculos
                .Include(v => v.Marca)
                .Include(v => v.Categoria)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parametro))
            {
                parametro = parametro.Trim();
                query = query.Where(v =>
                    v.PlacaVehiculo.Contains(parametro) ||
                    v.ModeloVehiculo.Contains(parametro) ||
                    v.CodigoInternoVehiculo.Contains(parametro) ||
                    v.Marca.NombreMarca.Contains(parametro));
            }

            query = query.OrderBy(v => v.ModeloVehiculo);

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<VehiculoEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        public async Task<List<VehiculoEntity>> ConsultarVehiculosDisponiblesAsync(
            DateTime fechaInicio,
            DateTime fechaFin)
        {
            // Vehículos que NO tienen reservas activas en el rango solicitado
            var vehiculosOcupados = _context.Reservas
                .Where(r => (r.ResEstado == ReservaEstados.Pendiente ||
                             r.ResEstado == ReservaEstados.Confirmada ||
                             r.ResEstado == ReservaEstados.ConfirmadaLegacy) &&
                            r.ResFechaInicio < fechaFin &&
                            r.ResFechaFin > fechaInicio)
                .Select(r => r.ResIdVehiculo);

            return await _context.Vehiculos
                .Include(v => v.Marca)
                .Include(v => v.Categoria)
                .Include(v => v.Localizacion)
                .Where(v =>
                    !v.EsEliminado &&
                    v.EstadoVehiculo == VehiculoEstados.Activo &&
                    v.Marca.EstadoMarca == CatalogoEstados.Activo && !v.Marca.EsEliminado &&
                    v.Categoria.EstadoCategoria == CatalogoEstados.Activo && !v.Categoria.EsEliminado &&
                    !vehiculosOcupados.Contains(v.IdVehiculo))
                .OrderBy(v => v.PrecioBaseDia)
                .ToListAsync();
        }

        // ═══════════════════════════════════════════════════
        // CONDUCTORES
        // ═══════════════════════════════════════════════════

        public async Task<PagedResult<ConductorEntity>> ConsultarConductoresPaginadoAsync(
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Conductores
                .OrderBy(c => c.ConApellido1)
                .ThenBy(c => c.ConNombre1)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<ConductorEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        // ═══════════════════════════════════════════════════
        // CLIENTES
        // ═══════════════════════════════════════════════════

        public async Task<PagedResult<ClienteEntity>> ConsultarClientesPaginadoAsync(
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Clientes
                .OrderBy(c => c.CliApellidos)
                .ThenBy(c => c.CliNombres)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<ClienteEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        // ═══════════════════════════════════════════════════
        // RESERVAS
        // ═══════════════════════════════════════════════════

        public async Task<PagedResult<ReservaEntity>> ConsultarReservasPaginadoAsync(
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Vehiculo)
                    .ThenInclude(v => v.Marca)
                .OrderByDescending(r => r.ResFechaRegistroUtc)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<ReservaEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        public async Task<PagedResult<ReservaEntity>> ConsultarReservasPorEstadoAsync(
            string estado,
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Reservas
                .Include(r => r.Cliente)
                .Include(r => r.Vehiculo)
                .Where(r => r.ResEstado == estado)
                .OrderByDescending(r => r.ResFechaInicio)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<ReservaEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }

        // ═══════════════════════════════════════════════════
        // AUDITORÍA
        // ═══════════════════════════════════════════════════

        public async Task<PagedResult<AuditoriaEntity>> ConsultarAuditoriaPaginadoAsync(
            int paginaActual,
            int tamanoPagina)
        {
            var query = _context.Auditorias
                .OrderByDescending(a => a.FechaEventoUtc)
                .AsQueryable();

            var totalRegistros = await query.CountAsync();

            var items = await query
                .Skip((paginaActual - 1) * tamanoPagina)
                .Take(tamanoPagina)
                .ToListAsync();

            return new PagedResult<AuditoriaEntity>
            {
                Items = items,
                TotalRegistros = totalRegistros,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina
            };
        }
    }
}
