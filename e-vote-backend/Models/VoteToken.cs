namespace EVote.Models;

public class VoteToken
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int EventId { get; set; }
    public string Code { get; set; } = ""; // contoh: EV-8K2F-9QX1
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }

    public Order? Order { get; set; }
    public VotingEvent? Event { get; set; }
}
