using Microsoft.AspNetCore.Mvc;
using Realmart.Api.Models;
using Realmart.Api.Services;

namespace Realmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public ActionResult<ProductSearchResponse> GetProducts(
            [FromQuery] string? searchTerm,
            [FromQuery] string? category,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 12)
        {
            var request = new ProductSearchRequest
            {
                SearchTerm = searchTerm,
                Category = category,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Page = page,
                PageSize = pageSize
            };

            var response = _productService.SearchProducts(request);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetProduct(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpGet("{id}/related")]
        public ActionResult<List<Product>> GetRelatedProducts(int id, [FromQuery] int count = 4)
        {
            var relatedProducts = _productService.GetRelatedProducts(id, count);
            return Ok(relatedProducts);
        }

        [HttpGet("categories")]
        public ActionResult<List<string>> GetCategories()
        {
            var categories = _productService.GetCategories();
            return Ok(categories);
        }
    }
}

