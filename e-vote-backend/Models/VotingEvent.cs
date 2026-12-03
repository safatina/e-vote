namespace EVote.Models;

public class VotingEvent
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; } = true;

    public List<Candidate> Candidates { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}
