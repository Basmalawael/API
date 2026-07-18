using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class ProductqueryParams
    {
        public int? BrandId { get; set; }

        public int? TypeId { get; set; }

        public string? Search { get; set; }

        public ProductSort Sort { get; set; }

        public int PageIndex { get; set; }

        private const int MaxPageSize = 10;
        private const int DefaultPageSize = 5;


        private int PageSize;
        public int pageSize
        {
            get => PageSize;

            set => PageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? DefaultPageSize : value);
        }
    }
}
