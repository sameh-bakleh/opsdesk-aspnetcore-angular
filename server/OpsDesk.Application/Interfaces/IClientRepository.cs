using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Application.Interfaces;

public interface IClientRepository
{
    Task<Client?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<Client>> GetPagedAsync(ClientQuery query, CancellationToken cancellationToken = default);
    Task AddAsync(Client client, CancellationToken cancellationToken = default);
    void Update(Client client);
    void SoftDelete(Client client);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
