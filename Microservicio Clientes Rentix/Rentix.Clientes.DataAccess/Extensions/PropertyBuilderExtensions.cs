using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Clientes.DataAccess.Constants;

namespace Rentix.Clientes.DataAccess.Extensions;

public static class PropertyBuilderExtensions
{
    public static PropertyBuilder<DateTime> IsTimestamptzUtc(this PropertyBuilder<DateTime> builder) =>
        builder.HasColumnType(PostgresColumnTypes.Timestamptz);

    public static PropertyBuilder<DateTime?> IsTimestamptzUtc(this PropertyBuilder<DateTime?> builder) =>
        builder.HasColumnType(PostgresColumnTypes.Timestamptz);

    public static PropertyBuilder<DateOnly> IsPostgresDate(this PropertyBuilder<DateOnly> builder) =>
        builder.HasColumnType(PostgresColumnTypes.Date);
}
