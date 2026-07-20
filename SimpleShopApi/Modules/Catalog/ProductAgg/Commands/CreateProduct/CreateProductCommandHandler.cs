using MediatR;
using SimpleShopApi.Contracts;
using SimpleShopApi.Data;
using SimpleShopApi.Data.Repositories;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand,long>
    {

        private readonly IProductRepository productRepository;
        private readonly IUnitOfWork unitOfWork;

        public CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            this.productRepository = productRepository;
            this.unitOfWork = unitOfWork;
        }

        async Task<long> IRequestHandler<CreateProductCommand, long>.Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            Product newProduct = new(request.Name, request.Description, request.Keywords,
            request.PictureUrl, request.Price);
            await productRepository.AddAsync(newProduct);
            await unitOfWork.CommitAsync();
            return newProduct.Id;
        }
    }
}
