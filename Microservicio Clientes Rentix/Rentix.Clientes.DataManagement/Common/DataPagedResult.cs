namespace Rentix.Clientes.DataManagement.Common;

public class DataPagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public long TotalRecords { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalRecords / Math.Max(PageSize, 1));
}
