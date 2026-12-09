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
        public async Task<ActionResult<GetProductsResponse>> GetProducts(GetProductsRequest request)
        {
            var products = await service.GetProductsAsync(request.ToCommand());
            return Ok(GetProductsResponse.From(products));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetProductResponse>> GetProduct(int id)
        {
            var product = await service.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(GetProductResponse.From(product));
        }
    }
}
