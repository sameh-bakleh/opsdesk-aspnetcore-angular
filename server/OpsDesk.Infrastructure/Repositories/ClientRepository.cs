using Microsoft.EntityFrameworkCore;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.Interfaces;
using OpsDesk.Domain.Entities;
using OpsDesk.Infrastructure.Persistence;

namespace OpsDesk.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly OpsDeskDbContext _db;

    public ClientRepository(OpsDeskDbContext db) => _db = db;

    public Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<PagedResult<Client>> GetPagedAsync(ClientQuery query, CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.Size, 1, 100);

        IQueryable<Client> q = _db.Clients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(c =>
                c.Name.ToLower().Contains(term) ||
                c.Company.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term));
        }

        if (query.Active.HasValue)
            q = q.Where(c => c.IsActive == query.Active.Value);

        q = ApplySorting(q, query.SortBy, query.SortDir);

        var total = await q.CountAsync(cancellationToken);
        var items = await q.Skip((page - 1) * size).Take(size).ToListAsync(cancellationToken);

        return new PagedResult<Client>
        {
            Items = items,
            Page = page,
            Size = size,
            TotalCount = total
        };
    }

    public Task AddAsync(Client client, CancellationToken cancellationToken = default) =>
        _db.Clients.AddAsync(client, cancellationToken).AsTask();

    public void Update(Client client) => _db.Clients.Update(client);

    public void SoftDelete(Client client)
    {
        client.IsDeleted = true;
        client.UpdatedAt = DateTime.UtcNow;
        _db.Clients.Update(client);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);

    private static IQueryable<Client> ApplySorting(IQueryable<Client> q, string? sortBy, string? sortDir)
    {
        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
        return (sortBy?.ToLowerInvariant()) switch
        {
            "company" => desc ? q.OrderByDescending(c => c.Company) : q.OrderBy(c => c.Company),
            "email" => desc ? q.OrderByDescending(c => c.Email) : q.OrderBy(c => c.Email),
            "createdat" => desc ? q.OrderByDescending(c => c.CreatedAt) : q.OrderBy(c => c.CreatedAt),
            _ => desc ? q.OrderByDescending(c => c.Name) : q.OrderBy(c => c.Name)
        };
    }
}
