using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;
using OpsDesk.Infrastructure.Persistence;

namespace OpsDesk.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OpsDeskDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<OpsDeskDbContext>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var useInMemory = string.Equals(configuration["Database:UseInMemory"], "true", StringComparison.OrdinalIgnoreCase);

        if (useInMemory)
            await db.Database.EnsureCreatedAsync();
        else
            await db.Database.MigrateAsync();

        if (await db.Users.AnyAsync())
        {
            logger.LogInformation("Database already seeded.");
            return;
        }

        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var agentId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        var admin = new User
        {
            Id = adminId,
            Email = "admin@opsdesk.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        var agent = new User
        {
            Id = agentId,
            Email = "agent@opsdesk.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Agent123!"),
            Role = UserRole.Agent,
            CreatedAt = DateTime.UtcNow
        };

        var clientA = new Client
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            Name = "Jane Cooper",
            Company = "Northwind Traders",
            Email = "jane@northwind.example",
            Phone = "+1 555-0100",
            Notes = "Enterprise support contract.",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-30),
            CreatedBy = adminId
        };

        var clientB = new Client
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            Name = "Robert Fox",
            Company = "Contoso Ltd",
            Email = "robert@contoso.example",
            Phone = "+1 555-0101",
            IsActive = true,
            CreatedAt = DateTime.UtcNow.AddDays(-14),
            CreatedBy = adminId
        };

        var tickets = new[]
        {
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Login issues on mobile app",
                Description = "Users report intermittent login failures on iOS.",
                Status = TicketStatus.Open,
                Priority = TicketPriority.High,
                ClientId = clientA.Id,
                AssignedUserId = agentId,
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                CreatedBy = adminId
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Invoice export timeout",
                Description = "CSV export fails for accounts with >5k rows.",
                Status = TicketStatus.InProgress,
                Priority = TicketPriority.Medium,
                ClientId = clientB.Id,
                AssignedUserId = agentId,
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                CreatedBy = adminId
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Password reset email delay",
                Description = "Reset emails arrive after 15+ minutes.",
                Status = TicketStatus.Resolved,
                Priority = TicketPriority.Low,
                ClientId = clientA.Id,
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                CreatedBy = agentId
            }
        };

        db.Users.AddRange(admin, agent);
        db.Clients.AddRange(clientA, clientB);
        db.Tickets.AddRange(tickets);
        await db.SaveChangesAsync();

        logger.LogInformation("Database seeded with default users, clients, and tickets.");
    }
}
