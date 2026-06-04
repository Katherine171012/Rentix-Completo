using Microsoft.EntityFrameworkCore;
using Rentix.Clientes.DataAccess.Constants;

namespace Rentix.Clientes.DataAccess.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyUtcDateTimeColumns(this ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType != typeof(DateTime) && property.ClrType != typeof(DateTime?))
                    continue;

                var columnType = property.GetColumnType();
                if (string.Equals(columnType, PostgresColumnTypes.Date, StringComparison.OrdinalIgnoreCase))
                    continue;

                property.SetColumnType(PostgresColumnTypes.Timestamptz);
            }
        }
    }
}
