using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KanziSozluk.Application.Common.Models
{
    public abstract class PaginatedData
    {
        public int Total { get; set; }
        public int PageSize { get; set; }
        public int Page { get; set; }
        public int PageCount => (int)(Math.Ceiling(Total / (double)PageSize));
    }
}
