using Microsoft.EntityFrameworkCore;
using Rentix.Seguridad.DataAccess.Constants;

namespace Rentix.Seguridad.DataAccess.Extensions;

public static class ModelBuilderExtensions
{
    /// <summary>
    /// Asegura que todas las propiedades DateTime del modelo usen timestamptz (compatible con UTC).
    /// </summary>
    public static void ApplyUtcDateTimeColumns(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetColumnType(PostgresColumnTypes.Timestamptz);
                }
            }
        }
    }
}
