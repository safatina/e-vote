using EVote.DTOs.Orders;

namespace EVote.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponseDto> CreateOrderAsync(int userId, CreateOrderDto dto);
    Task<OrderResponseDto> PayOrderAsync(int userId, int orderId);
    Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId);
    Task<List<TokenDto>> GetMyTokensAsync(int userId);
}
