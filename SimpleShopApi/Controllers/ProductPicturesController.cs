using Microsoft.AspNetCore.Mvc;
using SimpleShopApi.Commands.ProductPictureAgg;
using SimpleShopApi.Contracts;
using SimpleShopApi.Dtos;
using SimpleShopApi.Models.ProductPictureAgg;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SimpleShopApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductPicturesController : ControllerBase
    {
        private readonly IProductPictureRepository _productPictureRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ProductPicturesController(IProductPictureRepository productPictureRepository, IUnitOfWork unitOfWork)
        {
            _productPictureRepository = productPictureRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PageRequestParameters @params)
        {
            EntitySpecification<ProductPicture> spec = new(@params.CurrentPage, @params.PageSize,
            (x => x.CreationDateTime.Ticks), true);

            List<ProductPictureDto> pictures = await _productPictureRepository.GetAllAsync(spec);
            return Ok(pictures);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(long id)
        {
            ProductPicture target = await _productPictureRepository.GetAsync(id);
            if (target == null)
                return NotFound();
            var result = new ProductPictureDto { Id = id,PictureUrl=target.PictureUrl,ProductId=target.ProductId ?? 0 };
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] CreateProductPictureCommand command)
        {
            var extension = Path.GetExtension(command.PictureFile.FileName);
            var fileName = Guid.NewGuid().ToString();
            string localPath = Path.Combine("Medias", "ProductPictures", $"{fileName}.{extension}");
            var path = Path.Combine(Directory.GetCurrentDirectory(), localPath);
            using var writeStream = new FileStream(path,FileMode.OpenOrCreate);
            await command.PictureFile.CopyToAsync(writeStream);

            ProductPicture productPicture = new(localPath);
            await _productPictureRepository.AddAsync(productPicture);
            await _unitOfWork.CommitAsync();

            return Ok(new { productPicture.Id, productPicture.PictureUrl });
        }

        // PUT api/<ProductPicturesController>/5
        [HttpPatch("{id}")]
        public async Task<IActionResult> AssignToProductAsync(long id,[FromBody] AssignPictureToProductCommand command)
        {
            ProductPicture target = await _productPictureRepository.GetAsync(id);
            if (target == null)
                return NotFound();
            target.Edit(command.ProductId);
            await _unitOfWork.CommitAsync();
            return NoContent();
        }

        // DELETE api/<ProductPicturesController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            ProductPicture target = await _productPictureRepository.GetAsync(id);
            if (target == null)
                return NotFound();
            target.Delete();
            await _unitOfWork.CommitAsync();
            return NoContent();
        }
    }
}
