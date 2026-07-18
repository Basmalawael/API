using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class PaginatedResult<TEntity>
    {
        // Cotr هو اللي هيحط الكلام ده مش احنا ...
        public PaginatedResult( int pageIndex, int pageSize, int pageCount, IReadOnlyList<TEntity> data)
        {
         
            
            PageIndex = pageIndex;
            PageSize = pageSize;
            PageCount = pageCount;
            Data = data;
        }


        public int PageIndex { get; }
        public int PageSize { get;  }
        public int PageCount { get;  }
        public IReadOnlyList<TEntity> Data { get; set; }

    }
}
