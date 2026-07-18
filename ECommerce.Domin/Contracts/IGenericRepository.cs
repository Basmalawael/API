using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface IGenericRepository<TEntity , TKey> where TEntity : BaseEntite<TKey>
    {
        // 5 Method :
        void Add(TEntity entity); //Local
        void Update(TEntity entity);    //Local
        void Remove(TEntity entity); //Local 

        Task<TEntity?> GetByIdAsync(TKey id , CancellationToken ct = default);

        Task<TEntity?> GetByIdAsync(ISpecification<TEntity , TKey> specification, CancellationToken ct = default);
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);

        Task<IReadOnlyList<TEntity>> GetAllAsync( ISpecification<TEntity , TKey> specification,CancellationToken ct = default);
        Task<int> CountAsync( ISpecification<TEntity , TKey>specification , CancellationToken ct = default);
    }
}
