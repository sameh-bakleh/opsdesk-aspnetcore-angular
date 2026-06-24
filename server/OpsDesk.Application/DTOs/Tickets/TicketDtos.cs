namespace OpsDesk.Application.DTOs.Tickets;

public record TicketDto(
    Guid Id,
    string Title,
    string Description,
    string Status,
    string Priority,
    Guid ClientId,
    string ClientName,
    Guid? AssignedUserId,
    string? AssignedUserEmail,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateTicketRequest(
    string Title,
    string Description,
    string Status,
    string Priority,
    Guid ClientId,
    Guid? AssignedUserId);

public record UpdateTicketRequest(
    string Title,
    string Description,
    string Status,
    string Priority,
    Guid ClientId,
    Guid? AssignedUserId);

public record TicketQuery(
    int Page = 1,
    int Size = 10,
    string? Search = null,
    string? Status = null,
    string? Priority = null,
    Guid? ClientId = null,
    Guid? AssignedUserId = null,
    string? SortBy = "createdAt",
    string? SortDir = "desc");
