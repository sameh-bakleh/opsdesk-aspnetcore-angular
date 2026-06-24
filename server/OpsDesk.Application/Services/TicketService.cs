using FluentValidation;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Tickets;
using OpsDesk.Application.Interfaces;
using OpsDesk.Application.Mapping;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;

namespace OpsDesk.Application.Services;

public interface ITicketService
{
    Task<PagedResult<TicketDto>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default);
    Task<TicketDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TicketDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default);
    Task<TicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateTicketRequest> _createValidator;
    private readonly IValidator<UpdateTicketRequest> _updateValidator;

    public TicketService(
        ITicketRepository ticketRepository,
        IClientRepository clientRepository,
        IUserRepository userRepository,
        ICurrentUserService currentUser,
        IValidator<CreateTicketRequest> createValidator,
        IValidator<UpdateTicketRequest> updateValidator)
    {
        _ticketRepository = ticketRepository;
        _clientRepository = clientRepository;
        _userRepository = userRepository;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PagedResult<TicketDto>> GetPagedAsync(TicketQuery query, CancellationToken cancellationToken = default)
    {
        var page = await _ticketRepository.GetPagedAsync(query, cancellationToken);
        return EntityMapper.ToDto(page);
    }

    public async Task<TicketDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Ticket '{id}' was not found.");
        return EntityMapper.ToDto(ticket);
    }

    public async Task<TicketDto> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_createValidator, request, cancellationToken);
        await EnsureClientExistsAsync(request.ClientId, cancellationToken);
        await EnsureAssignedUserExistsAsync(request.AssignedUserId, cancellationToken);

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = Enum.Parse<TicketStatus>(request.Status),
            Priority = Enum.Parse<TicketPriority>(request.Priority),
            ClientId = request.ClientId,
            AssignedUserId = request.AssignedUserId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        await _ticketRepository.AddAsync(ticket, cancellationToken);
        await _ticketRepository.SaveChangesAsync(cancellationToken);

        var created = await _ticketRepository.GetByIdAsync(ticket.Id, cancellationToken);
        return EntityMapper.ToDto(created!);
    }

    public async Task<TicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_updateValidator, request, cancellationToken);

        var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Ticket '{id}' was not found.");

        await EnsureClientExistsAsync(request.ClientId, cancellationToken);
        await EnsureAssignedUserExistsAsync(request.AssignedUserId, cancellationToken);

        ticket.Title = request.Title.Trim();
        ticket.Description = request.Description.Trim();
        ticket.Status = Enum.Parse<TicketStatus>(request.Status);
        ticket.Priority = Enum.Parse<TicketPriority>(request.Priority);
        ticket.ClientId = request.ClientId;
        ticket.AssignedUserId = request.AssignedUserId;
        ticket.UpdatedAt = DateTime.UtcNow;

        _ticketRepository.Update(ticket);
        await _ticketRepository.SaveChangesAsync(cancellationToken);

        var updated = await _ticketRepository.GetByIdAsync(id, cancellationToken);
        return EntityMapper.ToDto(updated!);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Ticket '{id}' was not found.");

        _ticketRepository.SoftDelete(ticket);
        await _ticketRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureClientExistsAsync(Guid clientId, CancellationToken cancellationToken)
    {
        if (await _clientRepository.GetByIdAsync(clientId, cancellationToken) is null)
            throw new NotFoundException($"Client '{clientId}' was not found.");
    }

    private async Task EnsureAssignedUserExistsAsync(Guid? userId, CancellationToken cancellationToken)
    {
        if (userId is null) return;
        if (await _userRepository.GetByIdAsync(userId.Value, cancellationToken) is null)
            throw new NotFoundException($"User '{userId}' was not found.");
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T instance, CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(instance, cancellationToken);
        if (!result.IsValid)
        {
            throw new Common.ValidationException(result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
    }
}
