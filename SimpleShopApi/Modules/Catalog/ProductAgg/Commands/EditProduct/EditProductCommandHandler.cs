using MediatR;
using SimpleShopApi.Contracts;
using SimpleShopApi.Data;
using SimpleShopApi.Data.Repositories;
using SimpleShopApi.Modules.Catalog.ProductAgg.Commands.EditProduct;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Commands.CreateProduct
{
    public class EditProductCommandHandler : IRequestHandler<EditProductCommand>
    {

        private readonly IProductRepository productRepository;
        private readonly IUnitOfWork unitOfWork;

        public EditProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            this.productRepository = productRepository;
            this.unitOfWork = unitOfWork;
        }

        public async Task Handle(EditProductCommand command, CancellationToken cancellationToken)
        {
            Product target = await productRepository.GetAsync(command.Id);
            target.Edit(command.Name, command.Description, command.Keywords, command.PictureUrl, command.Price);
            await unitOfWork.CommitAsync();
        }
    }
}
