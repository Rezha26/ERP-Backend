using System;
using System.Collections.Generic;

namespace ERPMono.Helpers
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public int? NextPage
        {
            get
            {
                // Calculate the next page number if applicable
                return (PageNumber * PageSize) >= TotalCount ? (int?)null : PageNumber + 1;
            }
        }

        public int? PreviousPage
        {
            get
            {
                // Calculate the previous page number if applicable
                return PageNumber <= 1 ? (int?)null : PageNumber - 1;
            }
        }
    }
}
