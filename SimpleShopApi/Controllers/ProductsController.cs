using MediatR;
using Microsoft.AspNetCore.Mvc;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Contracts;
using SimpleShopApi.Dtos;
using SimpleShopApi.Modules.Catalog.ProductAgg.Commands;
using SimpleShopApi.Modules.Catalog.ProductAgg.Commands.CreateProduct;
using SimpleShopApi.Modules.Catalog.ProductAgg.Commands.EditProduct;
using SimpleShopApi.Modules.Catalog.ProductAgg.Contracts;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;
using System.Threading.Tasks;

namespace SimpleShopApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {

        private readonly ILogger<ProductsController> _logger;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMediator _mediator;
        public ProductsController(ILogger<ProductsController> logger, IProductRepository productRepository, IUnitOfWork unitOfWork, IMediator mediator)
        {
            _logger = logger;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _mediator = mediator;
        }

        [HttpGet("getAll",Name = "GetAllProducts")]
        public async Task<IActionResult> GetAllAsync([FromQuery]PageRequestParameters @params)
        {

            EntitySpecification<Product> spec = new(@params.CurrentPage,@params.PageSize,
                (x=>x.CreationDateTime.Ticks),true);

            List<ProductDto> products=await  _productRepository.GetAllAsync(spec);
            return Ok(products);
        }

        [HttpGet("get/{id}", Name = "GetProduct")]
        public async Task<IActionResult> Get(long id)
        {

            Product product = await _productRepository.GetAsync(id);
            var result = new ProductDto { Id = product.Id,Description=product.Description,Name=product.Name};
            return Ok(product);
        }


        [HttpPost("create", Name = "CreateProduct")]
        public async Task<ActionResult<ApiCommandResponseBase<long>>> Create(CreateProductCommand command)
        {
            var id = await _mediator.Send(command);


            return Ok(id);
        }

        [HttpDelete("delete/{id}", Name = "DeleteProduct")]
        public async Task<ActionResult<ApiCommandResponseBase<long>>> DeleteAsync([FromRoute]DeleteProductCommand command)
        {
            await _mediator.Send(command);
            return NoContent();
        }
        [HttpPut("edit/{id}", Name = "EditProduct")]
        public async Task<ActionResult<ApiCommandResponseBase<long>>> EditAsync(EditProductCommand command)
        {

            await _mediator.Send(command);
            return NoContent();

        }
    }
}
