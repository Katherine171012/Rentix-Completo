namespace MicroservicioAutosDataAccess.Auditing
{
    /// <summary>
    /// Contexto de la petición HTTP (o job) para registrar auditoría con usuario e IP.
    /// </summary>
    public interface IAuditoriaEjecucionContext
    {
        string? UsuarioEjecutor { get; }

        string? IpOrigen { get; }
    }
}
