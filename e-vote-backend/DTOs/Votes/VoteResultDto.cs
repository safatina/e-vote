namespace EVote.DTOs.Votes;

public class VoteResultDto
{
    public int Rank { get; set; }
    public int CandidateId { get; set; }
    public string CandidateName { get; set; } = "";
    public string? Photo { get; set; }
    public int TotalVotes { get; set; }
    public double Percentage { get; set; }
}
