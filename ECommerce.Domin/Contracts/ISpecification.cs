using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface ISpecification <TEntity , TKey> where TEntity : BaseEntite<TKey>
    {
        // 1 ISpecification 
        // 2 BaseSpecification 

        // 3 Specification Evaluator 

        // 4 IGeneric                 // Params 
        // 5 Generic                  //Prams 

        // 6 Product With Brand And Type Specification 
        // 7 Services 



        ICollection<Expression<Func<TEntity , object>>> IncludeExpressions { get; }

        Expression<Func<TEntity , bool>> Criteria { get; }

        Expression<Func<TEntity , object>> OrderBy { get; }
        Expression<Func<TEntity , object>> OrderByDescending { get; }

        //Pagination :

        int Skip { get; }
        int Take { get; }
        // لو حصل Pagination True لو لا يبقا ب False
        bool ISPaginated { get; }

    }
}
