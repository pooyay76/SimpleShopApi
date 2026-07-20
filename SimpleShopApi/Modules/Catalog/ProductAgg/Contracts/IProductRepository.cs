using SimpleShopApi.Dtos;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Contracts
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task<Product> GetAsync(long id);
        Task<List<ProductDto>> GetAllAsync(EntitySpecification<Product> spec);
    }
}
