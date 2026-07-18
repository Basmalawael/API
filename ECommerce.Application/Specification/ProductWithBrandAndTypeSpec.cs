using ECommerce.Application.Common;
using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification
{
    public class ProductWithBrandAndTypeSpec : BaseSpecification <Product , int>
    {
        //Get All
        public ProductWithBrandAndTypeSpec(ProductqueryParams queryPrams) : base

            (p => (queryPrams.BrandId == null || p.BrandId == queryPrams.BrandId) 

            && (queryPrams.TypeId == null || p.TypeId == queryPrams.TypeId)

            && (string.IsNullOrWhiteSpace(queryPrams.Search) || p.Name.ToLower().Contains (queryPrams.Search.ToLower()))
            
            // لو السيرش جاي ب Null  اخرج و متكملش ||   
            // <<< قارن بين ال Name in Product And Name in Search >>>
            )

        // BrandId Is Not Null => ProductWithTypeandBrand in Spec Brand 
        // TypeId  Is Not Null => ProductWithTypeandBrand in Spec Type 
        // BrandId or TypeId  Is Not Null => ProductWithTypeandBrand in Spec Brand and Type

        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

            switch (queryPrams.Sort)
            {
                case ProductSort.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;

                case ProductSort.NameDesc:
                    AddOrderByDesc(p => p.Name);
                    break;

                case ProductSort.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
            
                case ProductSort.PriceDesc:
                    AddOrderByDesc(P => P.Price);
                    break;

                default:
                    AddOrderBy(P => P.Id);
                    break;

            }

            //Pagination :
            ApplyPagination(queryPrams.pageSize, queryPrams.PageIndex);


        }

        //Get Product By ID 
        public ProductWithBrandAndTypeSpec(int id ) : base (p=> p.Id == id)
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }

    }
}
