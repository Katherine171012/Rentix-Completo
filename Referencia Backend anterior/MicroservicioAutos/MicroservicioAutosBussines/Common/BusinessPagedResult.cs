using System;
using System.Collections.Generic;

namespace MicroservicioAutosBusiness.Common
{
    public class BusinessPagedResult<T>
    {
        public IReadOnlyCollection<T> Items { get; set; } = new List<T>().AsReadOnly();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public long TotalRecords { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);
    }
}
