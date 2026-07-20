using MediatR;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands.EditProduct
{
    public class EditProductCommand : IRequest
    {
        public long Id { get; init; }
        public string Name { get; init; }
        public string Description { get; init; }
        public string Keywords { get; init; }
        public string PictureUrl { get; init; }
        public double Price { get; init; }
    }
}
