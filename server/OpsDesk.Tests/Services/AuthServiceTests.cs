using FluentValidation;
using Moq;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Auth;
using OpsDesk.Application.Interfaces;
using OpsDesk.Application.Services;
using OpsDesk.Application.Validators;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;

namespace OpsDesk.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly IValidator<RegisterRequest> _registerValidator = new RegisterRequestValidator();
    private readonly IValidator<LoginRequest> _loginValidator = new LoginRequestValidator();

    private AuthService CreateSut() => new(
        _userRepository.Object,
        _tokenService.Object,
        _registerValidator,
        _loginValidator);

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsToken()
    {
        var password = "Admin123!";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@opsdesk.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        _userRepository.Setup(r => r.GetByEmailAsync(user.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _tokenService.Setup(t => t.GenerateToken(user.Id, user.Email, user.Role.ToString()))
            .Returns("test-token");

        var result = await CreateSut().LoginAsync(new LoginRequest(user.Email, password));

        Assert.Equal("test-token", result.Token);
        Assert.Equal(user.Email, result.Email);
        Assert.Equal("Admin", result.Role);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ThrowsUnauthorized()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@opsdesk.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correct"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        _userRepository.Setup(r => r.GetByEmailAsync(user.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            CreateSut().LoginAsync(new LoginRequest(user.Email, "wrong")));
    }

    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ThrowsConflict()
    {
        _userRepository.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateSut().RegisterAsync(new RegisterRequest("new@opsdesk.local", "Password123!", "Agent")));
    }
}
