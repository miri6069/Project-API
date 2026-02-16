using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project.DTOs;
using project.Interfaces;
using Microsoft.Extensions.Logging;

namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;
        public ProductController(
            IProductService productService,ILogger <ProductController> logger)
        {
            _productService = productService;
            _logger = logger; // הזרקת הלוגר
        }
        [HttpGet]
        [Route("GetAllProducts")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAllProducts()
        {
            _logger.LogInformation("שליפת כל המוצרים למכירה הסינית.");
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }
        [HttpGet]
        [Route("GetProductById/{id}")]
        public async Task<ActionResult<ProductResponseDto>> GetProductById(int id)
        {
            var product = await _productService.GetProductById(id);
            if (product == null)
            {
                _logger.LogWarning("ניסיון שליפת מוצר שלא קיים. מזהה: {ProductId}", id);
                return NotFound();
            }
            return Ok(product);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [Route("AddProduct")]
        public async Task<ActionResult<ProductResponseDto>> AddProduct([FromBody] ProductCreateDto productCreateDto)
        {
            var addedProduct = await _productService.AddProduct(productCreateDto);
            _logger.LogInformation("מנהל מערכת הוסיף מוצר חדש: {ProductName}", productCreateDto.Name);
            return Ok(addedProduct);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        [Route("DeleteProduct/{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            _logger.LogInformation("ניסיון מחיקת מוצר מזהה: {ProductId}", id);
            var result = await _productService.DeleteProductAsync(id);
            if (!result)
            {
                _logger.LogWarning("מחיקה נכשלה: מוצר {ProductId} לא נמצא.", id);
                return NotFound();
            }
            _logger.LogInformation("מוצר {ProductId} נמחק בהצלחה.", id);
            return NoContent();

        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("UpdateProduct/{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto productUpdateDto)
        {
            var product = await _productService.GetProductById(id);
            var result = await _productService.UpdateProductAsync(id, productUpdateDto);
            if (!result)
            {
                _logger.LogWarning("עדכון נכשל: מוצר {ProductId} לא נמצא.", id);
                return NotFound();
            }
            _logger.LogInformation("מוצר {ProductId} עודכן בהצלחה.", id);
            return NoContent();
        }
        [HttpGet]
        [Route("GetProductByName/{name}")]
        public async Task<ActionResult<ProductResponseDto?>> GetProductByName(string name)
        {
            _logger.LogInformation("חיפוש מוצר לפי שם: {ProductName}", name);
            var product = await _productService.GetProductByName(name);
            if (product == null)
            {
                _logger.LogWarning("לא נמצא מוצר בשם: {ProductName}", name);
                return NotFound();
            }
            return Ok(product);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetProductsBySponsor/{sponsorId}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductsBySponsor(int sponsorId)
        {
            var products = await _productService.GetProductsBySponsor(sponsorId);
            return Ok(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetProductsByNumOfBuyers/{numOfBuyers}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductsByNumOfBuyers(int numOfBuyers)
        {
            var products = await _productService.GetProductsByNumOfBuyers(numOfBuyers);
            return Ok(products);
        }
        [HttpGet]
        [Route("GetProductsByCategory/{categoryName}")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetProductsByCategory(string categoryName)
        {
            var products = await _productService.GetProductsByCategory(categoryName);
            return Ok(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetProductStatus/{productId}")]
        public async Task<ActionResult<ProductStatusDto?>> GetProductStatus(int productId)
        {
            _logger.LogInformation("בדיקת סטטוס והגרלה עבור מוצר {ProductId}", productId);
            var productStatus = await _productService.GetProductStatus(productId);
            if (productStatus == null)
            {
                return NotFound();
            }
            return Ok(productStatus);
        }
        [HttpGet]
        [Route("GetSortedProductByPrice")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetSortedProductByPrice()
        {
            var products = await _productService.GetSortedProductByPrice();
            return Ok(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetSortedProductByNumOfBuyers")]
        public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetSortedProductByNumOfBuyers()
        {
            var products = await _productService.GetSortedProductByNumOfBuyers();
            return Ok(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetAllProductsWithBuyers")]
        public async Task<ActionResult<IEnumerable<ProductWithBuyersDto>>> GetAllProductsWithBuyers()
        {
            var products = await _productService.GetAllProductsWithBuyers();
            return Ok(products);
        }

    }
}