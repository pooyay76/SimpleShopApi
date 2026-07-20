using Microsoft.AspNetCore.Mvc;
using SimpleShopApi.Commands.InventoryAgg;
using SimpleShopApi.Contracts;
using SimpleShopApi.Dtos;
using SimpleShopApi.Models.InventoryAgg;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SimpleShopApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        public InventoryController(IInventoryRepository inventoryRepository, IUnitOfWork unitOfWork)
        {
            _inventoryRepository = inventoryRepository;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<List<InventoryDto>>> GetAllAsync(PageRequestParameters @params)
        {
            EntitySpecification<Inventory> spec= new(@params.CurrentPage, @params.PageSize,(x=>x.CreationDateTime),true);
            return Ok(await _inventoryRepository.GetAllAsync(spec));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryDto>> Get(long id)
        {
            var target = await _inventoryRepository.GetByProductIdAsync(id);
            if (target == null)
                return NotFound();
            return Ok(new InventoryDto() { ProductId=target.ProductId,Quantity=target.Quantity,Id=id}); 
        }

        [HttpPost("/increase",Name ="IncreaseQuantity")]
        public async Task<IActionResult> PostAsync([FromBody] IncreaseProductQuantityCommand command)
        {
            var target = await _inventoryRepository.GetByProductIdAsync(command.ProductId);
            if (target == null)
                return NotFound();
            target.AddIncreaseOperation(command.Quantity, -1, "Test");
            await _unitOfWork.CommitAsync();
            return NoContent();


        }
        [HttpPost("/decrease", Name = "DecreaseQuantity")]
        public async Task<IActionResult> PostAsync([FromBody] DecreaseProductQuantityCommand command)
        {
            var target = await _inventoryRepository.GetByProductIdAsync(command.ProductId);
            if (target == null)
                return NotFound();
            target.AddReduceOperation(command.Quantity, -1, "Test",command.Message);
            await _unitOfWork.CommitAsync();
            return NoContent();
        }



    }
}
