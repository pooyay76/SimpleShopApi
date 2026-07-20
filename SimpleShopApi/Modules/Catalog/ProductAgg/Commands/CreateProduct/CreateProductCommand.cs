using MediatR;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands.CreateProduct
{
    public class CreateProductCommand : IRequest<long>
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public string Keywords { get; init; }
        public string PictureUrl { get; init; }
        public double Price { get; init; }
    }
}
