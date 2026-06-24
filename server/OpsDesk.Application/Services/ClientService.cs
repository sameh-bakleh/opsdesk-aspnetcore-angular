using FluentValidation;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.Interfaces;
using OpsDesk.Application.Mapping;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Application.Services;

public interface IClientService
{
    Task<PagedResult<ClientDto>> GetPagedAsync(ClientQuery query, CancellationToken cancellationToken = default);
    Task<ClientDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ClientDto> CreateAsync(CreateClientRequest request, CancellationToken cancellationToken = default);
    Task<ClientDto> UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class ClientService : IClientService
{
    private readonly IClientRepository _clientRepository;
    private readonly ICurrentUserService _currentUser;
    private readonly IValidator<CreateClientRequest> _createValidator;
    private readonly IValidator<UpdateClientRequest> _updateValidator;

    public ClientService(
        IClientRepository clientRepository,
        ICurrentUserService currentUser,
        IValidator<CreateClientRequest> createValidator,
        IValidator<UpdateClientRequest> updateValidator)
    {
        _clientRepository = clientRepository;
        _currentUser = currentUser;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<PagedResult<ClientDto>> GetPagedAsync(ClientQuery query, CancellationToken cancellationToken = default)
    {
        var page = await _clientRepository.GetPagedAsync(query, cancellationToken);
        return EntityMapper.ToDto(page);
    }

    public async Task<ClientDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Client '{id}' was not found.");
        return EntityMapper.ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(CreateClientRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_createValidator, request, cancellationToken);

        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Company = request.Company.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone.Trim(),
            Notes = request.Notes?.Trim(),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUser.UserId
        };

        await _clientRepository.AddAsync(client, cancellationToken);
        await _clientRepository.SaveChangesAsync(cancellationToken);
        return EntityMapper.ToDto(client);
    }

    public async Task<ClientDto> UpdateAsync(Guid id, UpdateClientRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateAsync(_updateValidator, request, cancellationToken);

        var client = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Client '{id}' was not found.");

        client.Name = request.Name.Trim();
        client.Company = request.Company.Trim();
        client.Email = request.Email.Trim().ToLowerInvariant();
        client.Phone = request.Phone.Trim();
        client.Notes = request.Notes?.Trim();
        client.IsActive = request.IsActive;
        client.UpdatedAt = DateTime.UtcNow;

        _clientRepository.Update(client);
        await _clientRepository.SaveChangesAsync(cancellationToken);
        return EntityMapper.ToDto(client);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var client = await _clientRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Client '{id}' was not found.");

        _clientRepository.SoftDelete(client);
        await _clientRepository.SaveChangesAsync(cancellationToken);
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
