using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rentix.Catalogo.DataAccess.Constants;

namespace Rentix.Catalogo.DataAccess.Extensions;

public static class PropertyBuilderExtensions
{
    public static PropertyBuilder<DateTime> IsTimestamptzUtc(this PropertyBuilder<DateTime> builder) =>
        builder.HasColumnType(PostgresColumnTypes.Timestamptz);

    public static PropertyBuilder<DateTime?> IsTimestamptzUtc(this PropertyBuilder<DateTime?> builder) =>
        builder.HasColumnType(PostgresColumnTypes.Timestamptz);
}
