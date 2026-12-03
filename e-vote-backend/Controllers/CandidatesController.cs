using EVote.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVote.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/candidates")]
public class CandidatesController : ControllerBase
{
    private readonly AppDbContext _db;
    public CandidatesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetByEvent(int eventId)
    {
        if (!await _db.VotingEvents.AnyAsync(e => e.Id == eventId))
            return NotFound(new { message = "Event tidak ditemukan." });

        var list = await _db.Candidates.AsNoTracking()
            .Where(c => c.EventId == eventId)
            .Select(c => new { c.Id, c.EventId, c.Name, c.Photo, c.Description })
            .ToListAsync();
        return Ok(list);
    }
}
