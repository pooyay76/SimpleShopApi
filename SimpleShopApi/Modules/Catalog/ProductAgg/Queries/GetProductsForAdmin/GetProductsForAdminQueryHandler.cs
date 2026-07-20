using MediatR;
using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Common.Helpers;
using SimpleShopApi.Data;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Queries.GetProductsForAdmin
{
    public class GetProductsForAdminQueryHandler : IRequestHandler<GetProductsForAdminQuery, GetProductsForAdminQueryResponse>
    {
        private readonly ShopContext _shopContext;

        public GetProductsForAdminQueryHandler(ShopContext shopContext)
        {
            _shopContext = shopContext;
        }

        public async Task<GetProductsForAdminQueryResponse> Handle(GetProductsForAdminQuery request, CancellationToken cancellationToken)
        {
            var resp = new GetProductsForAdminQueryResponse();

            var getCountTask = _shopContext.Products.CountAsync();

            EntitySpecification<Product> spec = new(request.CurrentPage,request.PageSize,(x=>x.CreationDateTime),true);

            var data = await _shopContext.Products.ApplySpecifications(spec).Select(x => new ProductForAdminQueryItemResponse
            {
                Description = x.Description,
                Id = x.Id,
                Name = x.Name,
                Picture = x.ProductPictures.FirstOrDefault().PictureUrl
            }).ToListAsync();

            resp.Success(data, spec.PageSize, await getCountTask);
            return resp;
        }
    }
}
