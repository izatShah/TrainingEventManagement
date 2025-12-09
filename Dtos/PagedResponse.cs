using System.Collections.Generic;

namespace Dtos
{
    public class PagedResponse<T>
    {
        public long Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public List<T> Items { get; set; } = new List<T>();
    }
}
