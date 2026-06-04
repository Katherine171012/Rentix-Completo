using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using MicroservicioAutosDataAccess.Auditing;
using MicroservicioAutosDataAccess.Context;
using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Interceptors
{
    /// <summary>
    /// Registra filas en AUDITORIA tras persistir cambios (INSERT/UPDATE/DELETE lógico o físico).
    /// </summary>
    public sealed class AuditoriaSaveChangesInterceptor : SaveChangesInterceptor
    {
        private static readonly AsyncLocal<bool> SuprimirAuditoria = new();

        private readonly IAuditoriaEjecucionContext _ejecucionContext;
        private readonly List<AuditoriaPendiente> _pendientes = new();

        public AuditoriaSaveChangesInterceptor(IAuditoriaEjecucionContext ejecucionContext)
        {
            _ejecucionContext = ejecucionContext;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            CapturarPendientes(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            CapturarPendientes(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            var r = base.SavedChanges(eventData, result);
            FlushAuditoriaSync(eventData.Context);
            return r;
        }

        public override async ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            var r = await base.SavedChangesAsync(eventData, result, cancellationToken);
            await FlushAuditoriaAsync(eventData.Context, cancellationToken);
            return r;
        }

        private void CapturarPendientes(DbContext? context)
        {
            _pendientes.Clear();
            if (SuprimirAuditoria.Value || context is not MicroservicioAutosDbContext db)
                return;

            foreach (var entry in db.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditoriaEntity)
                    continue;

                if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
                    continue;

                var tabla = entry.Metadata.GetTableName() ?? entry.Entity.GetType().Name;
                var operacion = entry.State switch
                {
                    EntityState.Added => "INSERT",
                    EntityState.Modified => "UPDATE",
                    EntityState.Deleted => "DELETE",
                    _ => null
                };

                if (operacion is null)
                    continue;

                string? idRegistro = null;
                string? datosAnteriores = null;
                string? datosNuevos = null;

                switch (entry.State)
                {
                    case EntityState.Added:
                        datosNuevos = SerializarEntidad(entry, useOriginal: false);
                        idRegistro = ObtenerClavePrimaria(entry, useOriginal: false);
                        break;
                    case EntityState.Modified:
                        datosAnteriores = SerializarPropiedadesModificadas(entry, useOriginal: true);
                        datosNuevos = SerializarPropiedadesModificadas(entry, useOriginal: false);
                        idRegistro = ObtenerClavePrimaria(entry, useOriginal: false);
                        break;
                    case EntityState.Deleted:
                        datosAnteriores = SerializarEntidad(entry, useOriginal: true);
                        idRegistro = ObtenerClavePrimaria(entry, useOriginal: true);
                        break;
                }

                _pendientes.Add(new AuditoriaPendiente(
                    tabla,
                    operacion,
                    idRegistro,
                    datosAnteriores,
                    datosNuevos));
            }
        }

        private void FlushAuditoriaSync(DbContext? context)
        {
            if (context is not MicroservicioAutosDbContext db || SuprimirAuditoria.Value || _pendientes.Count == 0)
                return;

            try
            {
                SuprimirAuditoria.Value = true;
                var usuario = string.IsNullOrWhiteSpace(_ejecucionContext.UsuarioEjecutor)
                    ? "sistema"
                    : _ejecucionContext.UsuarioEjecutor.Trim();
                if (usuario.Length > 100)
                    usuario = usuario[..100];

                foreach (var p in _pendientes)
                {
                    db.Auditorias.Add(CrearEntidad(p, usuario, _ejecucionContext.IpOrigen));
                }

                _pendientes.Clear();
                db.SaveChanges();
            }
            finally
            {
                SuprimirAuditoria.Value = false;
            }
        }

        private async Task FlushAuditoriaAsync(DbContext? context, CancellationToken cancellationToken)
        {
            if (context is not MicroservicioAutosDbContext db || SuprimirAuditoria.Value || _pendientes.Count == 0)
                return;

            try
            {
                SuprimirAuditoria.Value = true;
                var usuario = string.IsNullOrWhiteSpace(_ejecucionContext.UsuarioEjecutor)
                    ? "sistema"
                    : _ejecucionContext.UsuarioEjecutor.Trim();
                if (usuario.Length > 100)
                    usuario = usuario[..100];

                foreach (var p in _pendientes)
                {
                    db.Auditorias.Add(CrearEntidad(p, usuario, _ejecucionContext.IpOrigen));
                }

                _pendientes.Clear();
                await db.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                SuprimirAuditoria.Value = false;
            }
        }

        private static AuditoriaEntity CrearEntidad(
            AuditoriaPendiente p,
            string usuarioEjecutor,
            string? ipOrigen)
        {
            var ip = ipOrigen;
            if (!string.IsNullOrEmpty(ip) && ip.Length > 45)
                ip = ip[..45];

            return new AuditoriaEntity
            {
                AuditoriaGuid = Guid.NewGuid(),
                TablaAfectada = p.TablaAfectada,
                Operacion = p.Operacion,
                IdRegistroAfectado = p.IdRegistroAfectado,
                DatosAnteriores = Truncar(p.DatosAnteriores),
                DatosNuevos = Truncar(p.DatosNuevos),
                UsuarioEjecutor = usuarioEjecutor,
                IpOrigen = ip,
                FechaEventoUtc = DateTime.UtcNow,
                Activo = true
            };
        }

        private static string? Truncar(string? json)
        {
            if (string.IsNullOrEmpty(json))
                return json;
            const int max = 8000;
            return json.Length <= max ? json : json[..max];
        }

        private static string? ObtenerClavePrimaria(EntityEntry entry, bool useOriginal)
        {
            var key = entry.Metadata.FindPrimaryKey();
            if (key is null)
                return null;

            var parts = new List<string>();
            foreach (var prop in key.Properties)
            {
                var pe = entry.Property(prop.Name);
                var v = useOriginal ? pe.OriginalValue : pe.CurrentValue;
                parts.Add($"{prop.Name}={v}");
            }

            return string.Join(",", parts);
        }

        private static string? SerializarPropiedadesModificadas(EntityEntry entry, bool useOriginal)
        {
            var dict = new Dictionary<string, object?>();
            foreach (var prop in entry.Properties)
            {
                if (!prop.IsModified && entry.State == EntityState.Modified)
                    continue;

                if (prop.Metadata.IsConcurrencyToken)
                    continue;

                if (EsValorNoSerializable(prop.Metadata.ClrType))
                    continue;

                dict[prop.Metadata.Name] = useOriginal ? prop.OriginalValue : prop.CurrentValue;
            }

            return dict.Count == 0 ? null : JsonSerializer.Serialize(dict);
        }

        private static string? SerializarEntidad(EntityEntry entry, bool useOriginal)
        {
            var dict = new Dictionary<string, object?>();
            foreach (var prop in entry.Properties)
            {
                if (prop.Metadata.IsConcurrencyToken)
                    continue;

                if (EsValorNoSerializable(prop.Metadata.ClrType))
                    continue;

                dict[prop.Metadata.Name] = useOriginal ? prop.OriginalValue : prop.CurrentValue;
            }

            return dict.Count == 0 ? null : JsonSerializer.Serialize(dict);
        }

        private static bool EsValorNoSerializable(Type type)
        {
            if (type == typeof(byte[]))
                return true;
            return false;
        }

        private readonly record struct AuditoriaPendiente(
            string TablaAfectada,
            string Operacion,
            string? IdRegistroAfectado,
            string? DatosAnteriores,
            string? DatosNuevos);
    }
}
