using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Specification
{
    public class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntite<TKey>
    {
        // Collection Is Empty فاضي 

        // Include :
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions {get ;} = [];

        //Where :
        // شايله داتا واحده بسس 
        public Expression<Func<TEntity, bool>> Criteria { get; private set; }

        public Expression<Func<TEntity, object>> OrderBy  { get; private set; }

        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }

        public int Skip { get; private set; }

        public int Take { get; private set; }

        public bool ISPaginated { get; private set; }




        #region Mehod:

        // علشان اضيف بيستخدم ال Add :
        protected void AddInclude( Expression<Func<TEntity, object>> Include)
        {
            IncludeExpressions.Add(Include);
        }

        public BaseSpecification(Expression<Func<TEntity, bool>> critria)
        {
            Criteria = critria;
        }

        protected void AddOrderBy(Expression<Func<TEntity, object>> OrderByExp)
        {
            OrderBy = OrderByExp;
        }

        protected void AddOrderByDesc(Expression<Func<TEntity, object>> OrderByExpDesc)
        {
            OrderByDescending = OrderByExpDesc;
        }


        //Pagination :

        protected void ApplyPagination(int PageSize , int PageIndex)
        {
            // index يعتبر رقم الصفحه 
            ISPaginated = true;
            Take = PageSize;
               //          3  -1= 2   * 10  =20  
            Skip = (PageIndex - 1 ) * PageSize;
        }


        #endregion

    }
}
