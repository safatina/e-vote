using EVote.Helpers;
using EVote.Models;
using Microsoft.EntityFrameworkCore;

namespace EVote.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.AddRange(
                new User { Name = "Admin", Email = "admin@evote.com", Role = "Admin",
                           PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!") },
                new User { Name = "Demo User", Email = "user@evote.com", Role = "User",
                           PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!") });
        }

        var now = DateTime.UtcNow;

        var demoEvents = new List<VotingEvent>
        {
            new VotingEvent
            {
                Title = "Pemilihan Duta Ajak Main 2026",
                Description = "Dukung favoritmu! Beli ballot, dapatkan kode vote, lalu pilih kandidatmu.",
                StartDate = now.AddDays(-1),
                EndDate = now.AddDays(30),
                IsActive = true,
                Candidates =
                {
                    new Candidate { Name = "Aurora", Description = "Kandidat #1", Photo = "https://i.pravatar.cc/300?img=47" },
                    new Candidate { Name = "Bima",   Description = "Kandidat #2", Photo = "https://i.pravatar.cc/300?img=12" },
                    new Candidate { Name = "Citra",  Description = "Kandidat #3", Photo = "https://i.pravatar.cc/300?img=32" },
                    new Candidate { Name = "Dimas",  Description = "Kandidat #4", Photo = "https://i.pravatar.cc/300?img=15" },
                },
                Products =
                {
                    new Product { Name = "1 Ballot", Price = 5000, BallotQty = 1 },
                    new Product { Name = "Paket 10 Ballot", Price = 40000, BallotQty = 10 },
                    new Product { Name = "Paket 50 Ballot", Price = 175000, BallotQty = 50 },
                }
            },
            new VotingEvent
            {
                Title = "Turnamen Esports Ajak Main Cup",
                Description = "Dukung tim favoritmu untuk menjadi juara Ajak Main Cup.",
                StartDate = now.AddDays(-2),
                EndDate = now.AddDays(12),
                IsActive = true,
                Candidates =
                {
                    new Candidate { Name = "Nebula Squad", Description = "Tim esports #1", Photo = "https://i.pravatar.cc/300?img=11" },
                    new Candidate { Name = "Vortex Gaming", Description = "Tim esports #2", Photo = "https://i.pravatar.cc/300?img=13" },
                    new Candidate { Name = "Phoenix Force", Description = "Tim esports #3", Photo = "https://i.pravatar.cc/300?img=14" },
                    new Candidate { Name = "Cosmic Five", Description = "Tim esports #4", Photo = "https://i.pravatar.cc/300?img=16" },
                },
                Products =
                {
                    new Product { Name = "1 Ballot", Price = 5000, BallotQty = 1 },
                    new Product { Name = "Paket 10 Ballot", Price = 40000, BallotQty = 10 },
                    new Product { Name = "Paket 50 Ballot", Price = 175000, BallotQty = 50 },
                }
            },
            new VotingEvent
            {
                Title = "Duta Kampus Ajak Main 2026",
                Description = "Kenali calon duta kampus dan dukung pilihanmu.",
                StartDate = now.AddDays(-3),
                EndDate = now.AddDays(14),
                IsActive = true,
                Candidates =
                {
                    new Candidate { Name = "Nadia Putri", Description = "Calon duta #1", Photo = "https://i.pravatar.cc/300?img=25" },
                    new Candidate { Name = "Raka Pratama", Description = "Calon duta #2", Photo = "https://i.pravatar.cc/300?img=33" },
                    new Candidate { Name = "Alya Ramadhani", Description = "Calon duta #3", Photo = "https://i.pravatar.cc/300?img=45" },
                    new Candidate { Name = "Fajar Nugraha", Description = "Calon duta #4", Photo = "https://i.pravatar.cc/300?img=53" },
                },
                Products =
                {
                    new Product { Name = "1 Ballot", Price = 5000, BallotQty = 1 },
                    new Product { Name = "Paket 10 Ballot", Price = 40000, BallotQty = 10 },
                    new Product { Name = "Paket 50 Ballot", Price = 175000, BallotQty = 50 },
                }
            },
            new VotingEvent
            {
                Title = "Pemilihan Ketua BEM 2026",
                Description = "Voting belum dibuka. Siapkan suaramu untuk memilih ketua BEM periode berikutnya.",
                StartDate = now.AddDays(7),
                EndDate = now.AddDays(37),
                IsActive = true,
                Candidates =
                {
                    new Candidate { Name = "Nadia", Description = "Kandidat #1", Photo = "https://i.pravatar.cc/300?img=5" },
                    new Candidate { Name = "Raka",  Description = "Kandidat #2", Photo = "https://i.pravatar.cc/300?img=11" },
                    new Candidate { Name = "Salsa", Description = "Kandidat #3", Photo = "https://i.pravatar.cc/300?img=44" },
                    new Candidate { Name = "Fajar", Description = "Kandidat #4", Photo = "https://i.pravatar.cc/300?img=13" },
                },
                Products =
                {
                    new Product { Name = "1 Ballot", Price = 5000, BallotQty = 1 },
                    new Product { Name = "Paket 10 Ballot", Price = 40000, BallotQty = 10 },
                    new Product { Name = "Paket 50 Ballot", Price = 175000, BallotQty = 50 },
                }
            },
            new VotingEvent
            {
                Title = "Voting Band Favorit 2025",
                Description = "Event sudah selesai. Lihat perolehan suara akhir dari band favorit pilihanmu.",
                StartDate = now.AddDays(-40),
                EndDate = now.AddDays(-10),
                IsActive = true,
                Candidates =
                {
                    new Candidate { Name = "The Lumin",    Description = "Kandidat #1", Photo = "https://i.pravatar.cc/300?img=21" },
                    new Candidate { Name = "Nada Kita",    Description = "Kandidat #2", Photo = "https://i.pravatar.cc/300?img=25" },
                    new Candidate { Name = "Ruang Akustik", Description = "Kandidat #3", Photo = "https://i.pravatar.cc/300?img=33" },
                },
                Products =
                {
                    new Product { Name = "1 Ballot", Price = 5000, BallotQty = 1 },
                    new Product { Name = "Paket 10 Ballot", Price = 40000, BallotQty = 10 },
                    new Product { Name = "Paket 50 Ballot", Price = 175000, BallotQty = 50 },
                }
            },
        };

        var existingTitles = await db.VotingEvents
            .Select(e => e.Title)
            .ToListAsync();

        foreach (var demo in demoEvents)
        {
            if (existingTitles.Contains(demo.Title))
                continue;

            db.VotingEvents.Add(demo);
        }

        await db.SaveChangesAsync();
        await SeedFinishedEventResultsAsync(db);
    }

    private static async Task SeedFinishedEventResultsAsync(AppDbContext db)
    {
        var finishedEvent = await db.VotingEvents
            .FirstOrDefaultAsync(e => e.Title == "Voting Band Favorit 2025")
            ?? throw new InvalidOperationException("Finished demo event was not seeded.");

        if (await db.Votes.AnyAsync(v => v.EventId == finishedEvent.Id))
            return;

        var candidates = await db.Candidates
            .Where(c => c.EventId == finishedEvent.Id)
            .OrderBy(c => c.Id)
            .Take(3)
            .ToListAsync();
        if (candidates.Count != 3)
            throw new InvalidOperationException("Finished demo event must have three candidates.");

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.EventId == finishedEvent.Id && p.BallotQty == 1)
            ?? throw new InvalidOperationException("Finished demo event must have a one-ballot product.");

        var voter = await db.Users
            .FirstOrDefaultAsync(u => u.Email == "demo-voter@evote.local");
        if (voter is null)
        {
            voter = new User
            {
                Name = "Demo Voter",
                Email = "demo-voter@evote.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString("N"))
            };
            db.Users.Add(voter);
            await db.SaveChangesAsync();
        }

        var voteCounts = new[] { 18, 12, 7 };
        var createdAt = finishedEvent.EndDate.AddDays(-1);
        var order = new Order
        {
            UserId = voter.Id,
            EventId = finishedEvent.Id,
            Status = OrderStatus.Paid,
            CreatedAt = createdAt,
            PaidAt = createdAt,
            TotalPrice = product.Price * voteCounts.Sum(),
            Items =
            {
                new OrderItem
                {
                    ProductId = product.Id,
                    Qty = voteCounts.Sum(),
                    UnitPrice = product.Price
                }
            }
        };

        for (var candidateIndex = 0; candidateIndex < candidates.Count; candidateIndex++)
        {
            for (var voteIndex = 0; voteIndex < voteCounts[candidateIndex]; voteIndex++)
            {
                var usedAt = createdAt.AddMinutes(candidateIndex * 60 + voteIndex);
                var token = new VoteToken
                {
                    Code = TokenGenerator.Generate(),
                    EventId = finishedEvent.Id,
                    IsUsed = true,
                    UsedAt = usedAt
                };
                order.Tokens.Add(token);
                db.Votes.Add(new Vote
                {
                    EventId = finishedEvent.Id,
                    CandidateId = candidates[candidateIndex].Id,
                    Token = token,
                    CreatedAt = usedAt
                });
            }
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync();
    }
}
