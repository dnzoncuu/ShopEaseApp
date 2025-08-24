using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ShopEaseApp.Business.Operations.Product;
using ShopEaseApp.Business.Operations.Product.Dtos;
using ShopEaseApp.Business.Types;
using ShopEaseApp.WebApi.Models;

namespace ShopEaseApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        public readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts()
        {
            var products= await _productService.GetAllProducts();
            return Ok(products);
        }
        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetProductByName(string name)
        {
            var product = await _productService.GetProductByName(name);
            if (product == null)
                return NotFound("Ürün bulunamadı");

            return Ok(product);
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product=await _productService.GetProduct(id);
            if (product == null)
            {
                return NotFound("Ürün bulunamadı");
            }
            return Ok(product);
        }
        [HttpPost("AddProduct")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProduct(ProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var product = new AddProductDto
            {
                ProductName = request.ProductName,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
            };

           var result = await _productService.AddProduct(product);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPatch("{id}/Price")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePrice(int id,int changeby)
        {
            var result=await _productService.UpdatePrice(id,changeby);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return NotFound(result.Message);
        }
        [HttpPut("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(int id,UpdateProductRequest request)
        {
            var updateDto = new UpdateProductDto
            {
                Id = id,
                ProductName = request.ProductName,
                Price = request.Price,
                StockQuantity = request.StockQuantity,
            };
            var result=await _productService.UpdateProduct(updateDto);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return NotFound(result.Message);
        }
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var result = await _productService.DeleteProduct(id);
            if (!result.IsSuccess)
            {
                return NotFound(result.Message);
            }
            return Ok(result.Message);
            
        }
    }
}
