using System.ComponentModel.DataAnnotations;

namespace EVote.DTOs.Orders;

public class CreateOrderDto
{
    [Required, MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    [Range(1, 1000)] public int Qty { get; set; }
}
