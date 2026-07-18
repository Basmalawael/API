using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Products;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Specification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repository
{
    public class GenericRepository<TEntity, TKey>(AppDbContext dbContext) : IGenericRepository<TEntity, TKey> where TEntity : BaseEntite<TKey>
    {


        public void Add(TEntity entity)
        => dbContext.Set<TEntity>().Add(entity);

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
        {
            //dbcontext .Set<TEntity>()... where ... Count 
            return await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(),specification).CountAsync();
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)

         => await dbContext.Set<TEntity>().ToListAsync(ct);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
        {
            // 1) Entry Ponit => dbcontext. Set<Tentity>()
            //2 Where XX
            //InCludes :

            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>() , specification);

            return await query.ToListAsync(ct);

        }

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)

        => await dbContext.Set<TEntity>().FindAsync(id ,ct);

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification, CancellationToken ct = default)
        {
            var query = SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specification);

            return await query.FirstOrDefaultAsync();
        }

        public void Remove(TEntity entity)

        => dbContext.Set<TEntity>().Remove(entity);

        public void Update(TEntity entity)

        => dbContext.Set<TEntity>().Update(entity);



    }
}
