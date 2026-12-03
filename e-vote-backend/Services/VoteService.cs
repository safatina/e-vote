using EVote.Data;
using EVote.DTOs.Votes;
using EVote.Exceptions;
using EVote.Models;
using EVote.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EVote.Services;

public class VoteService : IVoteService
{
    private readonly AppDbContext _db;
    public VoteService(AppDbContext db) => _db = db;

    public async Task CastVoteAsync(int userId, CastVoteDto dto)
    {
        var code = dto.TokenCode.Trim().ToUpperInvariant();

        await using var tx = await _db.Database.BeginTransactionAsync();

        var token = await _db.VoteTokens.Include(t => t.Event)
            .FirstOrDefaultAsync(t => t.Code == code)
            ?? throw new AppException("Kode vote tidak ditemukan.", 404);

        // Ballot hanya dapat digunakan oleh akun yang membelinya. Dengan begitu
        // vote yang berhasil pasti masuk ke riwayat akun pemilik ballot.
        var belongsToUser = await _db.Orders
            .AnyAsync(order => order.Id == token.OrderId && order.UserId == userId);
        if (!belongsToUser)
            throw new AppException("Kode vote ini bukan milik akunmu.", 403);

        if (token.IsUsed)
            throw new AppException("Kode vote sudah digunakan.", 409);

        var ev = token.Event!;
        var now = DateTime.UtcNow;
        if (!ev.IsActive || now < ev.StartDate || now > ev.EndDate)
            throw new AppException("Event voting sedang tidak aktif.");

        var candidateOk = await _db.Candidates
            .AnyAsync(c => c.Id == dto.CandidateId && c.EventId == token.EventId);
        if (!candidateOk)
            throw new AppException("Kandidat tidak valid untuk event ini.");

        // update atomik: hanya berhasil jika token belum terpakai (aman dari klik ganda/race)
        var affected = await _db.VoteTokens
            .Where(t => t.Id == token.Id && !t.IsUsed)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.IsUsed, true)
                .SetProperty(t => t.UsedAt, now));
        if (affected == 0)
            throw new AppException("Kode vote sudah digunakan.", 409);

        _db.Votes.Add(new Vote
        {
            EventId = token.EventId,
            CandidateId = dto.CandidateId,
            TokenId = token.Id,
            CreatedAt = now
        });
        await _db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    public async Task<List<VoteHistoryDto>> GetMyVotesAsync(int userId)
    {
        return await _db.Votes.AsNoTracking()
            .Where(v => v.Token!.Order!.UserId == userId)
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VoteHistoryDto
            {
                Id = v.Id,
                EventId = v.EventId,
                EventTitle = v.Event!.Title,
                CandidateId = v.CandidateId,
                CandidateName = v.Candidate!.Name,
                CandidatePhoto = v.Candidate.Photo,
                TokenCode = v.Token!.Code,
                CreatedAt = v.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<List<VoteResultDto>> GetResultsAsync(int eventId)
    {
        if (!await _db.VotingEvents.AnyAsync(e => e.Id == eventId))
            throw new AppException("Event tidak ditemukan.", 404);

        var counts = await _db.Votes
            .Where(v => v.EventId == eventId)
            .GroupBy(v => v.CandidateId)
            .Select(g => new { CandidateId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.CandidateId, x => x.Total);

        var candidates = await _db.Candidates.AsNoTracking()
            .Where(c => c.EventId == eventId).ToListAsync();

        int totalAll = counts.Values.Sum();

        return candidates
            .Select(c =>
            {
                counts.TryGetValue(c.Id, out var total);
                return new VoteResultDto
                {
                    CandidateId = c.Id,
                    CandidateName = c.Name,
                    Photo = c.Photo,
                    TotalVotes = total,
                    Percentage = totalAll == 0 ? 0 : Math.Round(total * 100.0 / totalAll, 1)
                };
            })
            .OrderByDescending(r => r.TotalVotes)
            .Select((r, i) => { r.Rank = i + 1; return r; })
            .ToList();
    }
}
