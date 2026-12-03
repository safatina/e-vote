using System.Security.Claims;
using EVote.DTOs.Orders;
using EVote.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EVote.Controllers;

[ApiController]
[Authorize]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    public OrdersController(IOrderService orders) => _orders = orders;

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> Create(CreateOrderDto dto)
        => Ok(await _orders.CreateOrderAsync(UserId, dto));

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseDto>>> MyOrders()
        => Ok(await _orders.GetMyOrdersAsync(UserId));

    [HttpPost("{id:int}/pay")]
    public async Task<ActionResult<OrderResponseDto>> Pay(int id)
        => Ok(await _orders.PayOrderAsync(UserId, id));

    [HttpGet("my-tokens")]
    public async Task<ActionResult<List<TokenDto>>> MyTokens()
        => Ok(await _orders.GetMyTokensAsync(UserId));
}
