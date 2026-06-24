using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.DTOs.Tickets;
using OpsDesk.Application.DTOs.Users;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Application.Mapping;

public static class EntityMapper
{
    public static ClientDto ToDto(Client entity) => new(
        entity.Id,
        entity.Name,
        entity.Company,
        entity.Email,
        entity.Phone,
        entity.Notes,
        entity.IsActive,
        entity.CreatedAt,
        entity.UpdatedAt);

    public static TicketDto ToDto(Ticket entity) => new(
        entity.Id,
        entity.Title,
        entity.Description,
        entity.Status.ToString(),
        entity.Priority.ToString(),
        entity.ClientId,
        entity.Client?.Name ?? string.Empty,
        entity.AssignedUserId,
        entity.AssignedUser?.Email,
        entity.CreatedAt,
        entity.UpdatedAt);

    public static UserDto ToDto(User entity) => new(
        entity.Id,
        entity.Email,
        entity.Role.ToString(),
        entity.CreatedAt);

    public static PagedResult<ClientDto> ToDto(PagedResult<Client> page) => new()
    {
        Items = page.Items.Select(ToDto).ToList(),
        Page = page.Page,
        Size = page.Size,
        TotalCount = page.TotalCount
    };

    public static PagedResult<TicketDto> ToDto(PagedResult<Ticket> page) => new()
    {
        Items = page.Items.Select(ToDto).ToList(),
        Page = page.Page,
        Size = page.Size,
        TotalCount = page.TotalCount
    };
}
