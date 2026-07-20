using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Common.Helpers;
using SimpleShopApi.Dtos;
using SimpleShopApi.Models.ProductPictureAgg;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Data.Repositories
{
    public class ProductPictureRepository : GenericRepositoryBase<ProductPicture, long>
    {
        private readonly ShopContext _shopContext;
        public ProductPictureRepository(ShopContext shopContext) : base(shopContext)
        {
            this._shopContext = shopContext;
        }
        public async Task<List<ProductPictureDto>> GetAllAsync(EntitySpecification<ProductPicture> spec)
        {
            return await _shopContext.ProductPictures.ApplySpecifications(spec)
                .Select(x => new ProductPictureDto()
                {
                    Id = x.Id,
                    PictureUrl = x.PictureUrl,
                    ProductId = x.ProductId ?? 0
                }).ToListAsync();
        }
    }
}
