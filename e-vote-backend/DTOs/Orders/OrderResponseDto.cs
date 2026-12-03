namespace EVote.DTOs.Orders;

public class OrderResponseDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = new();
    public List<TokenDto> Tokens { get; set; } = new();
}

public class OrderItemResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
}

public class TokenDto
{
    public string Code { get; set; } = "";
    public int EventId { get; set; }
    public string EventTitle { get; set; } = "";
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }
}
