using Microsoft.EntityFrameworkCore;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Tickets;
using OpsDesk.Application.Interfaces;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;
using OpsDesk.Infrastructure.Persistence;

namespace OpsDesk.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly OpsDeskDbContext _db;

    public TicketRepository(OpsDeskDbContext db) => _db = db;

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Tickets
            .AsNoTracking()
            .Include(t => t.Client)
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<PagedResult<Ticket>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.Size, 1, 100);

        IQueryable<Ticket> q = _db.Tickets
            .AsNoTracking()
            .Include(t => t.Client)
            .Include(t => t.AssignedUser);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(t =>
                t.Title.ToLower().Contains(term) ||
                t.Description.ToLower().Contains(term) ||
                t.Client.Name.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<TicketStatus>(query.Status, out var status))
            q = q.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(query.Priority) && Enum.TryParse<TicketPriority>(query.Priority, out var priority))
            q = q.Where(t => t.Priority == priority);

        if (query.ClientId.HasValue)
            q = q.Where(t => t.ClientId == query.ClientId.Value);

        if (query.AssignedUserId.HasValue)
            q = q.Where(t => t.AssignedUserId == query.AssignedUserId.Value);

        q = ApplySorting(q, query.SortBy, query.SortDir);

        var total = await q.CountAsync(cancellationToken);
        var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);

        return new PagedResult<Ticket>
        {
            Items = items,
            Page = page,
            Size = size,
            TotalCount = total
        };
    }

    public async Task<IReadOnlyList<Ticket>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        await _db.Tickets
            .AsNoTracking()
            .Include(t => t.Client)
            .Include(t => t.AssignedUser)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);

    public async Task<IDictionary<string, int>> GetCountsByStatusAsync(CancellationToken cancellationToken = default)
    {
        var counts = await _db.Tickets
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return Enum.GetNames<TicketStatus>()
            .ToDictionary(
                name => name,
                name => counts.FirstOrDefault(c => c.Status.ToString() == name)?.Count ?? 0);
    }

    public Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default) =>
        _db.Tickets.AddAsync(ticket, cancellationToken).AsTask();

    public void Update(Ticket ticket) => _db.Tickets.Update(ticket);

    public void SoftDelete(Ticket ticket)
    {
        ticket.IsDeleted = true;
        ticket.UpdatedAt = DateTime.UtcNow;
        _db.Tickets.Update(ticket);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);

    private static IQueryable<Ticket> ApplySorting(IQueryable<Ticket> q, string? sortBy, string? sortDir)
    {
        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy?.ToLowerInvariant()) switch
        {
            "title" => desc ? q.OrderByDescending(t => t.Title) : q.OrderBy(t => t.Title),
            "status" => desc ? q.OrderByDescending(t => t.Status) : q.OrderBy(t => t.Status),
            "priority" => desc ? q.OrderByDescending(t => t.Priority) : q.OrderBy(t => t.Priority),
            _ => desc ? q.OrderByDescending(t => t.CreatedAt) : q.OrderBy(t => t.CreatedAt)
        };
    }
}
