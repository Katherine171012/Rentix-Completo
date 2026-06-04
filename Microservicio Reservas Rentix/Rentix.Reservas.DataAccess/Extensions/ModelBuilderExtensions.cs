using Microsoft.EntityFrameworkCore;
using Rentix.Reservas.DataAccess.Constants;

namespace Rentix.Reservas.DataAccess.Extensions;

public static class ModelBuilderExtensions
{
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
