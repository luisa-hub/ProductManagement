using Microsoft.AspNetCore.Mvc;
using ProductManagement.Application;
using ProductManagement.Models;

namespace ProductManagement.Controllers
{
    [ApiController]
    [Route("api")]
    public class ProductManagementController : ControllerBase
    {
        private readonly ProductService _productService;
        public ProductManagementController(ProductService productService) { 
            _productService = productService;
        }


        [HttpPost]
        [Route("product")]
        [ProducesResponseType(typeof(Guid), 200)]
        public async Task<IActionResult> PostAsync(Product product)
        {
            var callback = await Task.Run(() => _productService.CreateProductAsync(product.Name, product.Price, product.Description, product.Stock));
            return Ok(callback);
        }

        [HttpPut]
        [Route("product/{productId:guid}")]
        [ProducesResponseType(typeof(void), 200)]
        public IActionResult Put(Guid productId, [FromBody] Product product)
        {
            _productService.UpdateProduct(productId, product.Name, product.Price, product.Description, product.Stock);
            return Ok();
        }

        [HttpDelete]
        [Route("product/{productId:guid}")]
        [ProducesResponseType(typeof(void), 200)]
        public IActionResult Delete(Guid productId)
        {
            _productService.DeleteProduct(productId);
            return Ok();
        }

        [HttpGet]
        [Route("product/{productId:guid}")]
        [ProducesResponseType(typeof(ProductViewModel), 200)]
        public IActionResult GetById(Guid productId)
        {
            var product = _productService.GetProductById(productId);
            return Ok(new ProductViewModel(product));
        }

        [HttpGet]
        [Route("products")]
        [ProducesResponseType(typeof(IEnumerable<ProductViewModel>), 200)]
        public IActionResult GetAll()
        {
            var products = _productService.GetAllProducts();

            List<ProductViewModel> productViewModelList = new List<ProductViewModel>();

            foreach (var product in products)
                productViewModelList.Add(new ProductViewModel(product));

            return Ok(productViewModelList);
        }
    }
}
