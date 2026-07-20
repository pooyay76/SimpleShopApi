using SimpleShopApi.Dtos;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;
using System.Linq.Expressions;

namespace SimpleShopApi.Contracts
{
    public interface IProductCategoryRepository
    {
        Task AddAsync(ProductCategory productCategory);
        Task<bool> ExistsAsync(Expression<Func<ProductCategory, bool>> predicate);
        Task UpdateAsync(ProductCategory productCategory);
        Task<ProductCategory> GetAsync(long id);
        Task<List<ProductCategoryDto>> GetAllAsync(EntitySpecification<ProductCategory> spec);
    }
}
