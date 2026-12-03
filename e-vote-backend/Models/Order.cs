namespace EVote.Models;

public enum OrderStatus { Pending, Paid, Cancelled }

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }

    public User? User { get; set; }
    public VotingEvent? Event { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public List<VoteToken> Tokens { get; set; } = new();
}
