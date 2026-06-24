using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Tickets;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<Ticket>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Ticket>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<IDictionary<string, int>> GetCountsByStatusAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    void Update(Ticket ticket);
    void SoftDelete(Ticket ticket);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
