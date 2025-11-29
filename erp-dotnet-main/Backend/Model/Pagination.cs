using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model
{
    public class Pagination

    {
        public string? searchTerm {get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}