using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelExNamespace
{
    public class SearchRequest
    {
        public int? CurrentPage { get; set; }
        public int? PageSize { get; set; }

    }

    public class MainSearchRequest : SearchRequest
    {
        public string? Name { get; set; }

        public int? Id { get; set; }
    }
}
