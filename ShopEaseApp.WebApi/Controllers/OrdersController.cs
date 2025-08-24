using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopEaseApp.Business.Operations.Order;
using ShopEaseApp.Business.Operations.Order.Dtos;
using ShopEaseApp.WebApi.Filters;
using ShopEaseApp.WebApi.Models;

namespace ShopEaseApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        [HttpGet("my-orders")]
        public async Task<IActionResult> GetMyOrders()
        {
           
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "Id");
            if (userIdClaim == null)
                return Unauthorized("Token geçersiz veya kullanıcı ID bulunamadı");

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Geçersiz kullanıcı ID");

            var orders = await _orderService.GetUserOrder(userId); 
            if (orders == null || !orders.Any())
                return NotFound("Kendi siparişiniz bulunamadı");

            return Ok(orders);
        }
        [HttpGet("{id}/Get-Order")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var result = await _orderService.GetOrder(id);
            if (result == null)
            {
                return NotFound("İlgili sipariş bulunamadı");
            }
            return Ok(result);
        }
        [HttpGet("All-Orders")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetOrders()
        {
            var result = await _orderService.GetOrders();
            return Ok(result);

        }
        [HttpGet("by-user/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserOrder(int userId)
        {
            var result = await _orderService.GetUserOrder(userId);
            if (result is null || !result.Any())
            {
                return NotFound("Bu kullanıcıya ait sipariş bulunamadı");
            }
            return Ok(result);
        }
        [HttpPost]
        [TimeControlFilter]
        public async Task<IActionResult> CreateOrder(OrderRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "Id");
            if (userIdClaim == null)
                return Unauthorized("Token geçersiz veya kullanıcı ID bulunamadı");

            if (!int.TryParse(userIdClaim.Value, out int userId))
                return BadRequest("Geçersiz kullanıcı ID");

            var orderDto = new OrderDto
            {
                UserId = userId, // claim'den alıyoruz
                Products = request.Products.Select(x => new OrderProductDto
                {
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                }).ToList()
            };

            var result = await _orderService.CreateOrder(orderDto);
            if (result.IsSuccess)
                return Ok(result.Message);

            return BadRequest(result.Message);
        }



        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var result = await _orderService.DeleteOrder(id);
            if (result.IsSuccess)
            {
                return Ok(result.Message);
            }
            return BadRequest(result.Message);
        }
        [HttpPatch("{orderId}/Update-products")]
        [Authorize(Roles = "Admin")]    
        public async Task<IActionResult> UpdateOrderProducts(int orderId,OrderUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            
            var dto = new OrderPatchDto
            {
                Id = orderId,
                Products = request.Products.Select(p => new OrderProductDto
                {
                    ProductId = p.ProductId,
                    Quantity = p.Quantity
                }).ToList()
            };

          
            var result = await _orderService.UpdateOrderProducts(dto);

            if (!result.IsSuccess)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
