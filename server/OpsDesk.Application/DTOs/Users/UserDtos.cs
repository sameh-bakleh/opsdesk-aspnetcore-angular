namespace OpsDesk.Application.DTOs.Users;

public record UserDto(Guid Id, string Email, string Role, DateTime CreatedAt);

public record CreateUserRequest(string Email, string Password, string Role);

public record UpdateUserRequest(string Email, string Role, string? Password);
