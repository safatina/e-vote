namespace EVote.Models;

public class Candidate
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = "";
    public string? Photo { get; set; }
    public string? Description { get; set; }

    public VotingEvent? Event { get; set; }
}
