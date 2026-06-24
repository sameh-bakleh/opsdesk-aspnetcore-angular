using OpsDesk.Application.DTOs.Tickets;

namespace OpsDesk.Application.DTOs.Dashboard;

public record DashboardSummaryDto(
    IDictionary<string, int> TicketCountsByStatus,
    IReadOnlyList<TicketDto> RecentTickets);
