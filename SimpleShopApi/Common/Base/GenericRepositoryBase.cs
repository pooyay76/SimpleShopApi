using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Data;
using SimpleShopApi.Models;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SimpleShopApi.Common.Base
{
    public class GenericRepositoryBase<TEntity,TKey> where TEntity : EntityBase<TKey>
    {
        private readonly ShopContext shopContext;

        public GenericRepositoryBase(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task<TEntity> GetAsync(TKey id)
        {
            return await shopContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<bool> ExistsAsync(Expression<Func<TEntity,bool>> predicate)
        {
            return await shopContext.Set<TEntity>().AnyAsync(predicate);
        }

        public Task UpdateAsync(TEntity entity) 
        {
            shopContext.Set<TEntity>().Update(entity);
            return Task.CompletedTask;
        }
        public async Task AddAsync(TEntity entity) 
        {
            await shopContext.Set<TEntity>().AddAsync(entity);
        }
    }
}
