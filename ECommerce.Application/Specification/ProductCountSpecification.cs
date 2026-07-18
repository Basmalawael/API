using ECommerce.Application.Common;
using ECommerce.Application.Specification;
using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Specification
{
    public class ProductCountSpecification: BaseSpecification<Product, int>
    {
        public ProductCountSpecification(ProductqueryParams queryPrams) : base

            (p => (queryPrams.BrandId == null || p.BrandId == queryPrams.BrandId)

            && (queryPrams.TypeId == null || p.TypeId == queryPrams.TypeId)

            && (string.IsNullOrWhiteSpace(queryPrams.Search) || p.Name.ToLower().Contains(queryPrams.Search.ToLower()))
            )


        {

        }
    }
}
