using SimpleShopApi.Dtos;
using SimpleShopApi.Models.ProductPictureAgg;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;
using System.Linq.Expressions;

namespace SimpleShopApi.Contracts
{
    public interface IProductPictureRepository
    {
            Task AddAsync(ProductPicture productPicture);
            Task<bool> ExistsAsync(Expression<Func<ProductPicture, bool>> predicate);
            Task UpdateAsync(ProductPicture productPicture);
            Task<ProductPicture> GetAsync(long id);
            Task<List<ProductPictureDto>> GetAllAsync(EntitySpecification<ProductPicture> spec);
    }
}
