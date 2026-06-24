using OpsDesk.Application.DTOs.Dashboard;
using OpsDesk.Application.Interfaces;
using OpsDesk.Application.Mapping;

namespace OpsDesk.Application.Services;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}

public class DashboardService : IDashboardService
{
    private readonly ITicketRepository _ticketRepository;

    public DashboardService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var counts = await _ticketRepository.GetCountsByStatusAsync(cancellationToken);
        var recent = await _ticketRepository.GetRecentAsync(5, cancellationToken);
        return new DashboardSummaryDto(counts, recent.Select(EntityMapper.ToDto).ToList());
    }
}
