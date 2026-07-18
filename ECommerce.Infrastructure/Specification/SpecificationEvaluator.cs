using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Products;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Specification
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity , TKey>
                                           (IQueryable<TEntity> entryPoint , 
                                          ISpecification<TEntity , TKey> spec )where TEntity : BaseEntite<TKey>
        {

            // 1. Entry point :
            var query = entryPoint;

            // 2. Where() :

            //dbcontext.Set<TEntity>().Where();
            if (spec.Criteria != null) // كده في Where  جايه 
            {
                query = query.Where(spec.Criteria);
            }

            // 3. Include() :
            //dbcontext.Set<TEntity>().Where().Include() ; 

            if (spec.IncludeExpressions.Any()) // في 
            {
                foreach (var expression in spec.IncludeExpressions)
                {
                    query = query.Include(expression);
                }
            }

            // 4. OrderBy:
            if(spec.OrderBy != null)
            {
                query = query.OrderBy(spec.OrderBy);
            }

           else if (spec.OrderByDescending != null) // لو فيه ضيفه في ال query
            {
                query = query.OrderByDescending(spec.OrderByDescending);
            }


            // 5. Pagination :
            if (spec.ISPaginated)  // لو ب True : 
            {
               query = query.Skip(spec.Skip).Take(spec.Take);   
            }

            return query;

        } 
        
    }
}
