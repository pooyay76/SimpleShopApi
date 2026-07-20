using MediatR;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands
{
    public class DeleteProductCommand : IRequest
    {
        public long Id { get; init; }
    }
}
