using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Common.Helpers;
using SimpleShopApi.Contracts;
using SimpleShopApi.Dtos;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;

namespace SimpleShopApi.Data.Repositories
{
    public class ProductCategoryRepository : GenericRepositoryBase<ProductCategory, long>, IProductCategoryRepository
    {
        private readonly ShopContext _shopContext;

        public ProductCategoryRepository(ShopContext shopContext) : base(shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<List<ProductCategoryDto>> GetAllAsync(EntitySpecification<ProductCategory> spec)
        {
            return await _shopContext.ProductCategories.ApplySpecifications(spec)
                .Select(x => new ProductCategoryDto()
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();
        }

    }
}
