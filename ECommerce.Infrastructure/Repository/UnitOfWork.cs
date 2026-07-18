using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Products;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        #region Connection :

        private readonly Dictionary<string, object> repositories = [];
        private readonly AppDbContext _dbContext;
        public UnitOfWork(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
    


        #endregion


        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntite<TKey>
        {
            var typeName = typeof(TEntity).Name;

            if(repositories.TryGetValue(typeName , out object? value))
           
                return (IGenericRepository < TEntity, TKey >)  value;

            else
            {
                var repo = new GenericRepository<TEntity, TKey>(_dbContext);
                repositories[typeName] = repo;
                return repo;


            }

        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default)
         => await _dbContext.SaveChangesAsync(ct);
    }
}
