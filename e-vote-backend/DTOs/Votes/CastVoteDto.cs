using System.ComponentModel.DataAnnotations;

namespace EVote.DTOs.Votes;

public class CastVoteDto
{
    [Required] public string TokenCode { get; set; } = "";
    public int CandidateId { get; set; }
}
