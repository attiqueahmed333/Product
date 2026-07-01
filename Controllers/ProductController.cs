using HIMS.Interfaces;
using HIMS.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HIMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductService ProductService;

        public ProductController(IProductService productService)
        {
            ProductService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var response = await ProductService.GetProductsAsync();
            return Ok(response);
        }

        [HttpGet("get-by-id")]
        public async Task<IActionResult> GetProductById(long productId)
        {
            var response = await ProductService.GetProductById(productId);
            return Ok(response);
        }

        [HttpPost("add-products")]

        public async Task<IActionResult> AddProducts(ProductRequestServiceModel serviceModel)
        {
            var response = await ProductService.AddProductAsync(serviceModel);
            if (response.IsSuccess)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

    }
}
