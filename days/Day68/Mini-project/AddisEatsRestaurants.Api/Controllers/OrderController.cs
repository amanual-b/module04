using AddisEatsRestaurants.Api.Services.OrderService;
using AddisEatsRestaurants.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using AddisEatsRestaurants.Api.Models;
using Microsoft.AspNetCore.Authorization;
using AddisEatsRestaurants.Api.Authorization;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEatsRestaurants.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IAuthorizationService _authorizationService;

    public OrderController(IOrderService orderService, IAuthorizationService authorizationService)
    {  
        _orderService = orderService;
        _authorizationService = authorizationService; 
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = _orderService.GetById(id);
        if(order == null)
        {
            return NotFound();
        }

        var result = await _authorizationService.AuthorizeAsync(
            User,
            order,
            OrderOperations.Read);

        if (!result.Succeeded)
        {
            return Forbid();
        }

        return Ok(order);
    }

    /// <summary>
    /// Places a new order for delivey
    /// </summary>
    ///
    /// <param name="request">
    /// Contains the restaurant, delivery area and order items
    /// </param>
    ///
    /// <response code="201">
    /// The order was successfully placed.
    /// </response>
    ///
    /// <response code="400">
    /// The submitted request contains invalid data.
    /// </response>
    ///
    /// <response code="404">
    /// The requested restaurant was not found.
    /// </response>
    ///
    /// <response code="409">
    /// The order conflict with the current restaurant.
    /// </response>

    [EnableRateLimiting("order")]
    [HttpPost()]
    [ProducesResponseType(
        typeof(Order),
        StatusCodes.Status201Created
    )]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest
    )]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound
    )]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status403Forbidden
    )]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict
    )]
    public IActionResult CreateOrder([FromBody] CreateOrderDTO createDTO)
    {
        var result = _orderService.CreateOrder(createDTO);

        if(!result.IsSuccess)
        {
            return Problem(
                title: result.Error?.Message,
                statusCode: result.Error?.Status,
                detail: result.Error?.Code
            );
        }

        var order = result.Value;
        
        return CreatedAtAction(nameof(GetById), new {id= order.Id}, order);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string newStatus)
    {
        var updateResult = await _orderService.UpdateOrderStatus(id, newStatus);

        if(!updateResult.IsSuccess)
        {
            return Problem(
                title: updateResult.Error?.Message,
                statusCode: updateResult.Error?.Status,
                detail: updateResult.Error?.Code
                );
        }

        return Ok(updateResult.Value);
    }
}