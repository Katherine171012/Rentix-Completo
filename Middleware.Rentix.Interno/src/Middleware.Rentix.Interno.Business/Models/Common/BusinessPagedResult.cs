namespace Middleware.Rentix.Interno.Business.Models.Common;

public class BusinessPagedResult<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public long TotalRecords { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalRecords / Math.Max(PageSize, 1));
}
