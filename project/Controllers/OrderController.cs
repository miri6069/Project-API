using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using project.DTOs;
using project.Interfaces;
using project.Models;
using Serilog.Core;
using System.Security.Claims;

namespace project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;
        public OrderController(
              IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger; // הזרקת הלוגר
        }
        // [HttpGet]
        // [Route("GetUsersByProduct/{productId}")]
        // public async Task<ActionResult<IEnumerable<UserResponseDto>>> GetUsersByProduct(int productId)
        //    {
        //        var users = await _orderService.GetUsersByProduct(productId);
        //    if(users == null || !users.Any())
        //    {
        //        return NotFound();
        //    }
        //        return Ok(users);
        //}
        [Authorize]
        [HttpPost]
        [Route("addItem")]
        public async Task<IActionResult> AddProductToOrder([FromBody] AddOrderItemDto orderItem)
        {
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null)
                {
                    _logger.LogWarning("ניסיון הוספת פריט ללא טוקן תקין");
                    return Unauthorized("User ID not found in token");
                }

                int userId = int.Parse(userIdClaim.Value);

                try
                {
                    await _orderService.AddItemToOrder(userId, orderItem);
                    _logger.LogInformation("משתמש {UserId} הוסיף מוצר {ProductId} לסל", userId, orderItem.ProductId);
                    return Ok(new { Message = "Product added to cart successfully" });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "שגיאה בהוספת מוצר לסל עבור משתמש {UserId}", userId);
                    return BadRequest(ex.Message);
                }
            }
        }
        [Authorize]
        [HttpGet]
        [Route("getOrder")]
        public async Task<ActionResult<OrderResponseDto>> GetOrderByUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token");
            }
            int userId = int.Parse(userIdClaim.Value);
            try
            {
                var order = await _orderService.GetOrderByUserId(userId);
                if (order == null)
                {
                    return NotFound("Order not found");
                }
                return Ok(order);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost]
        [Route("completeOrder")]
        public async Task<IActionResult> CompleteOrder()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token");
            }
            int userId = int.Parse(userIdClaim.Value);
            try
            {
                var result = await _orderService.CompleteOrder(userId);
                if (!result)
                {
                    _logger.LogWarning("סיום הזמנה נכשל עבור משתמש {UserId}", userId);
                    return BadRequest("Failed to complete the order");
                }
                _logger.LogInformation("מכירה סינית: משתמש {UserId} סיים רכישה בהצלחה", userId);
                return Ok(new { Message = "Order completed successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "שגיאה קריטית בסיום הזמנה למשתמש {UserId}", userId);
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost]
        [Route("removeItem/{productId}")]
        public async Task<ActionResult<OrderResponseDto>> RemoveItemFromOrder(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token");
            }
            int userId = int.Parse(userIdClaim.Value);
            try
            {
                var order = await _orderService.GetOrderByUserId(userId);

                if (order == null)
                {
                    return NotFound("Order not found");
                }
                var updatedOrder = await _orderService.RemoveItemFromOrder(order.Id, productId);
                _logger.LogInformation("מוצר {ProductId} הוסר מההזמנה {OrderId}", productId, order.Id);
                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "שגיאה בהסרת מוצר {ProductId} מהזמנה", productId);
                return BadRequest(ex.Message);
            }

        }

        [Authorize]
        [HttpPost]
        [Route("increaseItem/{productId}")]
        public async Task<ActionResult<OrderResponseDto>> IncreaseItemQuantity(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token");
            }
            int userId = int.Parse(userIdClaim.Value);
            try
            {
                var order = await _orderService.GetOrderByUserId(userId);
                if (order == null)
                {
                    return NotFound("Order not found");
                }
                var updatedOrder = await _orderService.IncreaseItemQuantity(order.Id, productId);
                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost]
        [Route("decreaseItem/{productId}")]
        public async Task<ActionResult<OrderResponseDto>> DecreaseItemQuantity(int productId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized("User ID not found in token");
            }
            int userId = int.Parse(userIdClaim.Value);
            try
            {
                var order = await _orderService.GetOrderByUserId(userId);
                if (order == null)
                {
                    return NotFound("Order not found");
                }
                var updatedOrder = await _orderService.DecreaseItemQuantity(order.Id, productId);
                return Ok(updatedOrder);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
    