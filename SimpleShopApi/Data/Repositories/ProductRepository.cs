using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Common.Helpers;
using SimpleShopApi.Dtos;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Data.Repositories
{
    public class ProductRepository : GenericRepositoryBase<Product, long>, IProductRepository
    {
        private readonly ShopContext _shopContext;

        public ProductRepository(ShopContext shopContext):base(shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<ProductDto>> GetAllAsync(EntitySpecification<Product> spec)
        {
            return await _shopContext.Products.ApplySpecifications(spec)
                .Select(x=>new ProductDto() { Description = x.Description,
                Id=x.Id,Name=x.Name}).ToListAsync();
        }

    }
}
