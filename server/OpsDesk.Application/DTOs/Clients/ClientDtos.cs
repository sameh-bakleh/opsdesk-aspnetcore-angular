namespace OpsDesk.Application.DTOs.Clients;

public record ClientDto(
    Guid Id,
    string Name,
    string Company,
    string Email,
    string Phone,
    string? Notes,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateClientRequest(
    string Name,
    string Company,
    string Email,
    string Phone,
    string? Notes,
    bool IsActive);

public record UpdateClientRequest(
    string Name,
    string Company,
    string Email,
    string Phone,
    string? Notes,
    bool IsActive);

public record ClientQuery(
    int Page = 1,
    int Size = 10,
    string? Search = null,
    bool? Active = null,
    string? SortBy = "name",
    string? SortDir = "asc");
