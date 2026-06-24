using Microsoft.EntityFrameworkCore;
using OpsDesk.Domain.Entities;

namespace OpsDesk.Infrastructure.Persistence;

public class OpsDeskDbContext : DbContext
{
    public OpsDeskDbContext(DbContextOptions<OpsDeskDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OpsDeskDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
