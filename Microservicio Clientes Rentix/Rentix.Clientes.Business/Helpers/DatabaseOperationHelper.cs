using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Npgsql;
using Rentix.Clientes.Business.Exceptions;

namespace Rentix.Clientes.Business.Helpers;

public static class DatabaseOperationHelper
{
    public const int ValidationQueryTimeoutSeconds = 30;
    public const int PersistTimeoutSeconds = 60;

    public static Task<T> ExecuteValidationQueryAsync<T>(
        ILogger logger,
        string operationName,
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken) =>
        ExecuteWithTimeoutAsync(logger, operationName, action, cancellationToken, ValidationQueryTimeoutSeconds);

    public static Task<T> ExecutePersistAsync<T>(
        ILogger logger,
        string operationName,
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken) =>
        ExecuteWithTimeoutAsync(logger, operationName, action, cancellationToken, PersistTimeoutSeconds);

    public static async Task<T> ExecuteWithTimeoutAsync<T>(
        ILogger logger,
        string operationName,
        Func<CancellationToken, Task<T>> action,
        CancellationToken cancellationToken,
        int timeoutSeconds)
    {
        logger.LogInformation("{Operation}: iniciando (timeout {Timeout}s)", operationName, timeoutSeconds);
        var sw = Stopwatch.StartNew();
        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);
        try
        {
            var result = await action(linkedCts.Token);
            sw.Stop();
            logger.LogInformation("{Operation}: completado en {ElapsedMs}ms", operationName, sw.ElapsedMilliseconds);
            return result;
        }
        catch (Exception ex) when (ShouldTreatAsDatabaseTimeout(ex, cancellationToken, timeoutCts))
        {
            sw.Stop();
            logger.LogError(
                ex,
                "{Operation}: timeout o fallo por tiempo de espera tras {ElapsedMs}ms",
                operationName,
                sw.ElapsedMilliseconds);
            throw new DatabaseTimeoutException(
                $"La operación '{operationName}' excedió el tiempo máximo de {timeoutSeconds} segundos. Intente nuevamente.",
                ex);
        }
    }

    private static bool ShouldTreatAsDatabaseTimeout(
        Exception ex,
        CancellationToken requestToken,
        CancellationTokenSource timeoutCts)
    {
        if (IsDatabaseTimeout(ex))
            return true;

        if (ex is OperationCanceledException or TaskCanceledException)
            return timeoutCts.IsCancellationRequested || IsDatabaseTimeout(ex);

        return false;
    }

    public static bool IsDatabaseTimeout(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is TimeoutException)
                return true;

            if (current is NpgsqlException npgsql &&
                (npgsql.SqlState is "57014" or "53300" ||
                 npgsql.Message.Contains("timeout", StringComparison.OrdinalIgnoreCase)))
                return true;

            if (current is PostgresException postgres &&
                postgres.SqlState is "57014" or "53300")
                return true;
        }

        return false;
    }
}
