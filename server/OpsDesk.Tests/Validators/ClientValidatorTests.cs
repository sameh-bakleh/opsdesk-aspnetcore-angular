using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.Validators;

namespace OpsDesk.Tests.Validators;

public class ClientValidatorTests
{
  private readonly CreateClientRequestValidator _validator = new();

    [Fact]
    public async Task CreateClientRequest_WithEmptyEmail_FailsValidation()
    {
        var request = new CreateClientRequest("Name", "Company", "", "555", null, true);
        var result = await _validator.ValidateAsync(request);
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateClientRequest.Email));
    }

    [Fact]
    public async Task CreateClientRequest_WithValidData_PassesValidation()
    {
        var request = new CreateClientRequest("Name", "Company", "user@example.com", "555", "notes", true);
        var result = await _validator.ValidateAsync(request);
        Assert.True(result.IsValid);
    }
}
