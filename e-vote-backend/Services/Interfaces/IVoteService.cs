using EVote.DTOs.Votes;

namespace EVote.Services.Interfaces;

public interface IVoteService
{
    Task CastVoteAsync(int userId, CastVoteDto dto);
    Task<List<VoteResultDto>> GetResultsAsync(int eventId);
    Task<List<VoteHistoryDto>> GetMyVotesAsync(int userId);
}
