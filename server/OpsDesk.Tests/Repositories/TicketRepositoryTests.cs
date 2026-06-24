using Microsoft.EntityFrameworkCore;
using OpsDesk.Application.DTOs.Tickets;
using OpsDesk.Domain.Entities;
using OpsDesk.Domain.Enums;
using OpsDesk.Infrastructure.Persistence;
using OpsDesk.Infrastructure.Repositories;

namespace OpsDesk.Tests.Repositories;

public class TicketRepositoryTests : IDisposable
{
    private readonly OpsDeskDbContext _db;
    private readonly TicketRepository _repository;

    public TicketRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<OpsDeskDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _db = new OpsDeskDbContext(options);
        SeedData();
        _repository = new TicketRepository(_db);
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByStatus()
    {
        var result = await _repository.GetPagedAsync(new TicketQuery(Status: "Open"));

        Assert.Single(result.Items);
        Assert.Equal(TicketStatus.Open, result.Items[0].Status);
    }

    [Fact]
    public async Task GetPagedAsync_FiltersByPriority()
    {
        var result = await _repository.GetPagedAsync(new TicketQuery(Priority: "Critical"));

        Assert.Single(result.Items);
        Assert.Equal(TicketPriority.Critical, result.Items[0].Priority);
    }

    [Fact]
    public async Task GetCountsByStatusAsync_ReturnsAllStatuses()
    {
        var counts = await _repository.GetCountsByStatusAsync();

        Assert.Equal(4, counts.Count);
        Assert.Equal(1, counts["Open"]);
        Assert.Equal(1, counts["InProgress"]);
    }

    private void SeedData()
    {
        var client = new Client
        {
            Id = Guid.NewGuid(),
            Name = "Client",
            Company = "Co",
            Email = "c@example.com",
            Phone = "1",
            CreatedAt = DateTime.UtcNow
        };

        _db.Clients.Add(client);
        _db.Tickets.AddRange(
            new Ticket { Id = Guid.NewGuid(), Title = "Open ticket", Description = "d", Status = TicketStatus.Open, Priority = TicketPriority.Low, ClientId = client.Id, CreatedAt = DateTime.UtcNow },
            new Ticket { Id = Guid.NewGuid(), Title = "Progress ticket", Description = "d", Status = TicketStatus.InProgress, Priority = TicketPriority.Medium, ClientId = client.Id, CreatedAt = DateTime.UtcNow },
            new Ticket { Id = Guid.NewGuid(), Title = "Critical ticket", Description = "d", Status = TicketStatus.Resolved, Priority = TicketPriority.Critical, ClientId = client.Id, CreatedAt = DateTime.UtcNow });
        _db.SaveChanges();
        _db.ChangeTracker.Clear();
    }

    public void Dispose() => _db.Dispose();
}
