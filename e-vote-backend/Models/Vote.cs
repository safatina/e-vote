namespace EVote.Models;

public class Vote
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public int CandidateId { get; set; }
    public int TokenId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public VotingEvent? Event { get; set; }
    public Candidate? Candidate { get; set; }
    public VoteToken? Token { get; set; }
}
