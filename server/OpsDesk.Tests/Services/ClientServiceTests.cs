using FluentValidation;
using Moq;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.Interfaces;
using OpsDesk.Application.Services;
using OpsDesk.Application.Validators;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Tests.Services;

public class ClientServiceTests
{
    private readonly Mock<IClientRepository> _clientRepository = new();
    private readonly Mock<ICurrentUserService> _currentUser = new();
    private readonly IValidator<CreateClientRequest> _createValidator = new CreateClientRequestValidator();
    private readonly IValidator<UpdateClientRequest> _updateValidator = new UpdateClientRequestValidator();

    private ClientService CreateSut() => new(
        _clientRepository.Object,
        _currentUser.Object,
        _createValidator,
        _updateValidator);

    [Fact]
    public async Task CreateAsync_WithValidRequest_PersistsClient()
    {
        var userId = Guid.NewGuid();
        _currentUser.Setup(c => c.UserId).Returns(userId);

        CreateClientRequest? captured = null;
        _clientRepository.Setup(r => r.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()))
            .Callback<Client, CancellationToken>((client, _) =>
            {
                captured = new CreateClientRequest(client.Name, client.Company, client.Email, client.Phone, client.Notes, client.IsActive);
            })
            .Returns(Task.CompletedTask);
        _clientRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var request = new CreateClientRequest("Jane Cooper", "Northwind", "jane@example.com", "+1 555-0100", null, true);
        var result = await CreateSut().CreateAsync(request);

        Assert.Equal("Jane Cooper", result.Name);
        Assert.Equal(userId, _currentUser.Object.UserId);
        Assert.NotNull(captured);
        _clientRepository.Verify(r => r.AddAsync(It.IsAny<Client>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        _clientRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Client?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateSut().GetByIdAsync(Guid.NewGuid()));
    }
}
