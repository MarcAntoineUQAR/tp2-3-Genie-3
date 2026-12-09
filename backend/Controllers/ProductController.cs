using backend.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Authorize]
    [Route("products")]
    public class ProductController(IProductService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] GetProductsRequest request)
        {
            var products = await service.GetProductsAsync(request.ToCommand());
            if (!products.Any())
            {
                return NotFound();
            }

            return Ok(products.Select(ProductDto.From));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct([FromQuery] int id)
        {
            var product = await service.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(ProductDto.From(product));
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<CategorieDto>>> GetCategories()
        {
            var categories = await service.GetCategoriesAsync();
            return Ok(categories.Select(CategorieDto.From));
        }
    }
}
