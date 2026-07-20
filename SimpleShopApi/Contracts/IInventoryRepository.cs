using SimpleShopApi.Dtos;
using SimpleShopApi.Models.InventoryAgg;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;
using System.Linq.Expressions;

namespace SimpleShopApi.Contracts
{
    public interface IInventoryRepository
    {
        Task AddAsync(Inventory inventory);
        Task<bool> ExistsAsync(Expression<Func<Inventory, bool>> predicate);
        Task UpdateAsync(Inventory inventory);
        Task<Inventory> GetByProductIdAsync(long productId);
        Task<List<InventoryDto>> GetAllAsync(EntitySpecification<Inventory> spec);
    }
}
