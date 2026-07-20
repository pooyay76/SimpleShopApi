using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Contracts;
using SimpleShopApi.Data;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;

namespace SimpleShopApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductCategoriesController : ControllerBase
    {
        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProductCategoriesController(IProductCategoryRepository productCategoryRepository,
            IUnitOfWork unitOfWork)
        {
            _productCategoryRepository = productCategoryRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: ProductCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductCategory>>> GetAll([FromQuery]
        PageRequestParameters @params)
        {
            EntitySpecification<ProductCategory> spec = new(@params.CurrentPage, @params.PageSize,
                (x => x.CreationDateTime), true);
            return Ok(await _productCategoryRepository.GetAllAsync(spec));
        }

        // GET: ProductCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductCategory>> GetProductCategory(long id)
        {
            var productCategory = await _productCategoryRepository.GetAsync(id);

            if (productCategory == null)
            {
                return NotFound();
            }

            return Ok(productCategory);
        }

        // PUT: ProductCategories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProductCategory(long id, ProductCategory productCategory)
        {
            if (id != productCategory.Id)
            {
                return BadRequest();
            }

            if(productCategory.Name.Length < 3 )
            {
                return BadRequest("Category name cannot be less than 3 characters");
            }

            await _productCategoryRepository.UpdateAsync(productCategory);

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (! await ProductCategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: ProductCategories
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ProductCategory>> PostProductCategory(ProductCategory productCategory)
        {
            await _productCategoryRepository.AddAsync(productCategory);
            await _unitOfWork.CommitAsync();

            return CreatedAtAction("GetProductCategory", new { id = productCategory.Id }, productCategory);
        }

        // DELETE: ProductCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductCategory(long id)
        {
            var productCategory = await _productCategoryRepository.GetAsync(id);
            if (productCategory == null)
            {
                return NotFound();
            }
            productCategory.Delete();
            await _unitOfWork.CommitAsync();

            return NoContent();
        }

        private async Task<bool> ProductCategoryExists(long id)
        {
            return await _productCategoryRepository.ExistsAsync(x=>x.Id==id);
        }
    }
}
