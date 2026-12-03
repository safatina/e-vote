using EVote.Data;
using EVote.DTOs.Votes;
using EVote.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVote.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IVoteService _votes;

    public EventsController(AppDbContext db, IVoteService votes)
    {
        _db = db;
        _votes = votes;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var now = DateTime.UtcNow;
        var list = await _db.VotingEvents.AsNoTracking()
            .OrderByDescending(e => e.StartDate)
            .Select(e => new
            {
                e.Id, e.Title, e.Description, e.StartDate, e.EndDate, e.IsActive,
                IsOpen = e.IsActive && now >= e.StartDate && now <= e.EndDate,
                CandidateCount = e.Candidates.Count
            })
            .ToListAsync();
        return Ok(list);
    }

    [HttpGet("{id:int}/results")]
    public async Task<ActionResult<List<VoteResultDto>>> Results(int id)
        => Ok(await _votes.GetResultsAsync(id));
}
