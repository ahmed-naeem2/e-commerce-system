using e_commerce_system.Context;
using e_commerce_system.Enum;
using e_commerce_system.IServices;
using e_commerce_system.Models;
using e_commerce_system.Models.DTO;
using e_commerce_system.Models.Response;
using e_commerce_system.QueryFilter;
using e_commerce_system.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace e_commerce_system.Controllers.Mobile
{
    [Route("api/mobile/[controller]")]
    [ApiController]
    public class OrderController:BaseController
    {
        private readonly MainAppDbContet _mainAppDbContext;
        private readonly IUserService   _userService;
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly PaginationService _paginationService;
        

                public OrderController(MainAppDbContet mainAppDbContext, IUserService userService, IOrderService orderService, ICartService cartService, PaginationService paginationService)
        {
            _mainAppDbContext = mainAppDbContext;
            _userService = userService;
            _orderService = orderService;
            _cartService = cartService;
            _paginationService = paginationService;
        }
        [Authorize]

       [HttpPost("Checkout")] 
       public async Task<IActionResult> Checkout()
        {
            var userId = _userService.GetCurrentUserId();
            if(userId == null)
            
                return Unauthorized(ErrorResponse("You must be logged in to place an order.",StatusCodes.Status401Unauthorized.ToString()));

                var orderoutputDTO = await _orderService.CheckoutAsync(userId.Value);

                if(orderoutputDTO == null)
                
                    return BadRequest(ErrorResponse("Checkout failed. Your cart is empty or an error occurred.",StatusCodes.Status400BadRequest.ToString()));


                






            return Ok(SuccessResponse(orderoutputDTO));

        }
   
  [Authorize]
   [HttpGet("ReviewOrder")]

   public async Task<IActionResult> ReviewOrder()
        {
            var userId=_userService.GetCurrentUserId();

            var cart=await _cartService.GetCurrentCart(userId);

            if(cart==null || !cart.Items.Any())
            return BadRequest(ErrorResponse("Your cart is empty. Please add items to your cart before reviewing your order.",StatusCodes.Status400BadRequest.ToString()));
                
                var order=Order.FromCart(cart);

                foreach(var item in cart.Items)
            {
                order.Items.Add(OrderItem.FromCartItem(item,item.Quantity*item.UnitPrice));
            }

            return Ok(SuccessResponse(OrderOutputDTO.FromOrder(order)));


            



        }
[HttpGet("GetOrderById/{orderId}")]

public async Task<IActionResult>GetOrderById(Guid orderId)
        {
            if(orderId==Guid.Empty)
            
                return BadRequest(ErrorResponse("Order ID cannot be empty.", StatusCodes.Status400BadRequest.ToString()));
            
            var Order=await _orderService.GetOrderByIdAWithItemsAsync(orderId);
            if(Order==null)
            {
                return NotFound(ErrorResponse($"Order with ID {orderId} not found.", StatusCodes.Status404NotFound.ToString()));
            }

            return Ok(SuccessResponse(OrderOutputDTO.FromOrder(Order)));
        }

[HttpPatch("CancelOrder/{orderId}")]
public async Task<IActionResult> CancelOrder(Guid orderId)
        {
            if(orderId==Guid.Empty)
            
                return BadRequest(ErrorResponse("Order ID cannot be empty.", StatusCodes.Status400BadRequest.ToString()));
            
            var order=await _orderService.GetOrderByIdAsync(orderId);

            if(order==null)
            {
                return NotFound(ErrorResponse($"Order with ID {orderId} not found.", StatusCodes.Status404NotFound.ToString()));
            }
            order.Status=OrderStatus.Cancelled;
            _mainAppDbContext.Orders.Update(order);

            await _orderService.SaveChangesAsync();

            return Ok(SuccessResponse($"Order with ID {orderId} has been cancelled successfully."));
            


        }

[HttpGet("GetAllOrders")]
public async Task<IActionResult> GetAllOrders([FromQuery] OrderQueryFilter filter)
        {
            var result= await _paginationService.GetAllOrders(filter);
            
            if(result.Data==null || !result.Data.Any())
            return Ok(" there are no orders yet");


            return Ok(SuccessResponse(result));
            
        }


   [Authorize]

    [HttpGet("MyOrders")]
          public async Task<IActionResult> GetMyOrders([FromQuery] int pageSize = 10, [FromQuery] OrderCursor? cursor = null)
          {
                var userId = _userService.GetCurrentUserId();
                if (userId == null)
                {
                 return Unauthorized(ErrorResponse("You must be logged in to view your orders.", StatusCodes.Status401Unauthorized.ToString()));
                }
    
                if(cursor != null && (cursor.LastOrderId == Guid.Empty || cursor.LastOrderDate == default))
                {
                    return BadRequest(ErrorResponse("Invalid cursor provided.", StatusCodes.Status400BadRequest.ToString()));
                }
                var result = await _paginationService.GetMyOrders(pageSize, userId.Value, cursor);
    
                return Ok(SuccessResponse(result));
          }
   
    }
}