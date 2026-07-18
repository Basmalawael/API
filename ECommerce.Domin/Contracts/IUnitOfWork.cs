using ECommerce.Domin.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domin.Contracts
{
    public interface IUnitOfWork
    {
        IGenericRepository<TEntity, TKey> GetRepository<TEntity , TKey>() where TEntity : BaseEntite<TKey>;
        Task<int>SaveChangesAsync(CancellationToken ct = default);
    }
}
