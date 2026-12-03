namespace EVote.DTOs.Votes;

public class VoteHistoryDto
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string EventTitle { get; set; } = "";
    public int CandidateId { get; set; }
    public string CandidateName { get; set; } = "";
    public string? CandidatePhoto { get; set; }
    public string TokenCode { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
