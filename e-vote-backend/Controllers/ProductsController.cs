using EVote.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVote.Controllers;

[ApiController]
[Route("api/events/{eventId:int}/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetByEvent(int eventId)
    {
        if (!await _db.VotingEvents.AnyAsync(e => e.Id == eventId))
            return NotFound(new { message = "Event tidak ditemukan." });

        var list = await _db.Products.AsNoTracking()
            .Where(p => p.EventId == eventId)
            .OrderBy(p => p.BallotQty)
            .Select(p => new { p.Id, p.EventId, p.Name, p.Price, p.BallotQty })
            .ToListAsync();
        return Ok(list);
    }
}
