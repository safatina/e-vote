using EVote.Data;
using EVote.DTOs.Orders;
using EVote.Exceptions;
using EVote.Helpers;
using EVote.Models;
using EVote.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EVote.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    public async Task<OrderResponseDto> CreateOrderAsync(int userId, CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            throw new AppException("Pilih minimal 1 produk.");

        // gabungkan item dengan ProductId yang sama
        var grouped = dto.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty));

        if (grouped.Values.Any(q => q < 1))
            throw new AppException("Jumlah produk tidak valid.");

        var ids = grouped.Keys.ToList();
        var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToListAsync();
        if (products.Count != ids.Count)
            throw new AppException("Ada produk yang tidak ditemukan.", 404);

        var eventIds = products.Select(p => p.EventId).Distinct().ToList();
        if (eventIds.Count != 1)
            throw new AppException("Satu order hanya boleh berisi produk dari satu event.");

        var ev = await _db.VotingEvents.FindAsync(eventIds[0])
                 ?? throw new AppException("Event tidak ditemukan.", 404);
        EnsureEventOpen(ev);

        var order = new Order
        {
            UserId = userId,
            EventId = ev.Id,
            Status = OrderStatus.Pending,
            Items = products.Select(p => new OrderItem
            {
                ProductId = p.Id,
                Qty = grouped[p.Id],
                UnitPrice = p.Price
            }).ToList()
        };
        order.TotalPrice = order.Items.Sum(i => i.UnitPrice * i.Qty);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        return await LoadResponseAsync(order.Id);
    }

    public async Task<OrderResponseDto> PayOrderAsync(int userId, int orderId)
    {
        await using var tx = await _db.Database.BeginTransactionAsync();

        var order = await _db.Orders
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId)
            ?? throw new AppException("Order tidak ditemukan.", 404);

        if (order.Status != OrderStatus.Pending)
            throw new AppException("Order ini sudah dibayar atau dibatalkan.");

        // (simulasi pembayaran: dianggap langsung berhasil)
        order.Status = OrderStatus.Paid;
        order.PaidAt = DateTime.UtcNow;

        int totalBallots = order.Items.Sum(i => i.Qty * (i.Product?.BallotQty ?? 0));
        var codes = new HashSet<string>();
        while (codes.Count < totalBallots) codes.Add(TokenGenerator.Generate());

        foreach (var code in codes)
            _db.VoteTokens.Add(new VoteToken { OrderId = order.Id, EventId = order.EventId, Code = code });

        await _db.SaveChangesAsync();
        await tx.CommitAsync();
        return await LoadResponseAsync(order.Id);
    }

    public async Task<List<OrderResponseDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _db.Orders.AsNoTracking()
            .Where(o => o.UserId == userId)
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Tokens).ThenInclude(t => t.Event)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapOrder).ToList();
    }

    public async Task<List<TokenDto>> GetMyTokensAsync(int userId)
    {
        return await _db.VoteTokens
            .Where(t => t.Order!.UserId == userId)
            .OrderByDescending(t => t.Id)
            .Select(t => new TokenDto
            {
                Code = t.Code,
                EventId = t.EventId,
                EventTitle = t.Event!.Title,
                IsUsed = t.IsUsed,
                UsedAt = t.UsedAt
            })
            .ToListAsync();
    }

    private static void EnsureEventOpen(VotingEvent ev)
    {
        var now = DateTime.UtcNow;
        if (!ev.IsActive || now < ev.StartDate || now > ev.EndDate)
            throw new AppException("Event voting sedang tidak aktif.");
    }

    private async Task<OrderResponseDto> LoadResponseAsync(int orderId)
    {
        var o = await _db.Orders.AsNoTracking()
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .Include(x => x.Tokens).ThenInclude(t => t.Event)
            .FirstAsync(x => x.Id == orderId);

        return MapOrder(o);
    }

    private static OrderResponseDto MapOrder(Order o) => new()
    {
        Id = o.Id,
        EventId = o.EventId,
        Status = o.Status.ToString(),
        TotalPrice = o.TotalPrice,
        CreatedAt = o.CreatedAt,
        PaidAt = o.PaidAt,
        Items = o.Items.Select(i => new OrderItemResponseDto
        {
            ProductId = i.ProductId,
            ProductName = i.Product?.Name ?? "",
            Qty = i.Qty,
            UnitPrice = i.UnitPrice
        }).ToList(),
        Tokens = o.Tokens.Select(t => new TokenDto
        {
            Code = t.Code,
            EventId = t.EventId,
            EventTitle = t.Event?.Title ?? "",
            IsUsed = t.IsUsed,
            UsedAt = t.UsedAt
        }).ToList()
    };
}
