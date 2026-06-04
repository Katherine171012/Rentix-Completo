using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;
using MicroservicioAutosDataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MicroservicioAutosDataAccess.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly MicroservicioAutosDbContext _context;

        public ClienteRepository(MicroservicioAutosDbContext context)
        {
            _context = context;
        }

        // ─── SIN TRACKING ──────────────────────────────────
        public async Task<ClienteEntity?> ObtenerPorIdAsync(int idCliente)
        {
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);
        }

        public async Task<ClienteEntity?> ObtenerPorIdentificacionAsync(string numeroIdentificacion)
        {
            var n = numeroIdentificacion.Trim();
            return await _context.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CliNumeroIdentificacion == n);
        }

        public async Task<bool> ExisteNumeroIdentificacionCualquierEstadoAsync(string numeroIdentificacion, int? excludeIdCliente)
        {
            var id = numeroIdentificacion.Trim().ToUpperInvariant();
            return await _context.Clientes
                .IgnoreQueryFilters()
                .AnyAsync(c =>
                    c.CliNumeroIdentificacion.ToUpper() == id &&
                    (excludeIdCliente == null || c.IdCliente != excludeIdCliente));
        }

        public async Task<bool> ExisteCorreoElectronicoCualquierEstadoAsync(string correoElectronico, int? excludeIdCliente)
        {
            var correo = correoElectronico.Trim().ToLowerInvariant();
            return await _context.Clientes
                .IgnoreQueryFilters()
                .AnyAsync(c =>
                    c.CliCorreoElectronico.ToLower() == correo &&
                    (excludeIdCliente == null || c.IdCliente != excludeIdCliente));
        }

        public async Task<List<ClienteEntity>> ListarAsync(bool soloActivos = false, bool inactivosAlFinal = false)
        {
            var q = _context.Clientes.AsNoTracking().AsQueryable();

            if (soloActivos)
                // Importante: evitar llamar métodos .NET dentro de la expresión (EF no siempre lo traduce).
                // Usamos comparación directa contra los valores esperados en BD.
                q = q.Where(c => c.CliEstado == ClienteEstados.Activo ||
                                 c.CliEstado == ClienteEstados.ActivoLegacy);

            q = inactivosAlFinal && !soloActivos
                ? q.OrderBy(c => (c.CliEstado == ClienteEstados.Activo || c.CliEstado == ClienteEstados.ActivoLegacy) ? 0 : 1)
                    .ThenBy(c => c.CliApellidos)
                    .ThenBy(c => c.CliNombres)
                : q.OrderBy(c => c.CliApellidos).ThenBy(c => c.CliNombres);

            return await q.ToListAsync();
        }

        // ─── CON TRACKING ──────────────────────────────────
        public async Task<ClienteEntity?> ObtenerParaActualizarAsync(int idCliente)
        {
            return await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);
        }

        // ─── COMANDOS ──────────────────────────────────────
        public async Task InsertarAsync(ClienteEntity cliente)
        {
            await _context.Clientes.AddAsync(cliente);
        }

        public async Task EliminarAsync(int idCliente, string? modificadoPorUsuario = null)
        {
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.IdCliente == idCliente);

            if (cliente == null) return;

            cliente.CliEsEliminado = true;
            cliente.CliEstado = ClienteEstados.Inactivo;
            cliente.CliFechaEliminacionUtc = DateTime.UtcNow;
            cliente.CliFechaInactivacionUtc = DateTime.UtcNow;
            cliente.CliAccionUltima = "INACTIVAR";
            if (!string.IsNullOrWhiteSpace(modificadoPorUsuario))
                cliente.CliModificadoPorUsuario = modificadoPorUsuario;
            cliente.CliFechaModificacionUtc = DateTime.UtcNow;
        }

        public async Task<int> GuardarCambiosAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
