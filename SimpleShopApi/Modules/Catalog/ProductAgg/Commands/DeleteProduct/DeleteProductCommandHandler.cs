using MediatR;
using SimpleShopApi.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Commands.EditProduct;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands.CreateProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand>
    {

        private readonly IProductRepository productRepository;
        private readonly IUnitOfWork unitOfWork;

        public DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            this.productRepository = productRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            Product target = await productRepository.GetAsync(command.Id);
            target.Delete();
            await unitOfWork.CommitAsync();
        }
    }
}
