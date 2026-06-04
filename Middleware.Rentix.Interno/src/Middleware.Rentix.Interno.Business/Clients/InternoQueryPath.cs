namespace Middleware.Rentix.Interno.Business.Clients;

internal static class InternoQueryPath
{
    public static string AppendQuery(string path, string? queryString)
    {
        if (string.IsNullOrWhiteSpace(queryString))
            return path;

        var q = queryString.Trim();
        if (q.StartsWith('?'))
            q = q[1..];

        return string.IsNullOrWhiteSpace(q) ? path : $"{path}?{q}";
    }
}
