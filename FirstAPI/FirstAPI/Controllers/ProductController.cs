using Microsoft.AspNetCore.Mvc;
using FirstAPI.Services;

namespace FirstAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        // Constructor Injection → Service bağlama
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_productService.GetAll());
        }


        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
                return NotFound("Ürün Bulunamadı");
            return Ok(product);
        }


        [HttpPost]
        public IActionResult Add([FromBody] string product)
        {
            _productService.Add(product);
            return Ok($"Ürün Eklendi: {product}");
        }


        [HttpPut]
        public IActionResult Update(int id, [FromBody] string newProduct)
        {
            _productService.Update(id, newProduct);
            return Ok($"Ürün Güncellendi: {newProduct}");
        }


        [HttpDelete]
        public IActionResult Delete(int id)
        {
            _productService.Delete(id);
            return Ok($"Ürün Silindi");
        }


    }
}
