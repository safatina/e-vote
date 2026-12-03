using System.Security.Claims;
using EVote.DTOs.Votes;
using EVote.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EVote.Controllers;

[ApiController]
[Route("api/votes")]
public class VotesController : ControllerBase
{
    private readonly IVoteService _votes;
    public VotesController(IVoteService votes) => _votes = votes;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Cast(CastVoteDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _votes.CastVoteAsync(userId, dto);
        return Ok(new { message = "Vote berhasil! Terima kasih." });
    }

    [Authorize]
    [HttpGet("my-votes")]
    public async Task<ActionResult<List<VoteHistoryDto>>> MyVotes()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await _votes.GetMyVotesAsync(userId));
    }
}
