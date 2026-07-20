using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Common.Helpers;
using SimpleShopApi.Contracts;
using SimpleShopApi.Dtos;
using SimpleShopApi.Models.InventoryAgg;
using System.Linq.Expressions;

namespace SimpleShopApi.Data.Repositories
{
    public class InventoryRepository : GenericRepositoryBase<Inventory,long>,IInventoryRepository
    {
        private readonly ShopContext shopContext;

        public InventoryRepository(ShopContext shopContext):base(shopContext) 
        {
            this.shopContext = shopContext;
        }

        public async Task<List<InventoryDto>> GetAllAsync(EntitySpecification<Inventory> spec)
        {
            return await shopContext.Inventories.ApplySpecifications(spec).Select(x=> new InventoryDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Quantity = x.Quantity
            }).ToListAsync();
        }

        public async Task<Inventory> GetByProductIdAsync(long productId)
        {
            return await shopContext.Inventories.FirstOrDefaultAsync(x=>x.ProductId == productId);
        }
    }
}
