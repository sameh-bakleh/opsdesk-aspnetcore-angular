using Microsoft.EntityFrameworkCore;
using OpsDesk.Application.Common;
using OpsDesk.Application.DTOs.Clients;
using OpsDesk.Application.Interfaces;
using OpsDesk.Domain.Entities;
using OpsDesk.Infrastructure.Persistence;

namespace OpsDesk.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly OpsDeskDbContext _db;

    public UserRepository(OpsDeskDbContext db) => _db = db;

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _db.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync(cancellationToken);

    public Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        _db.Users.AddAsync(user, cancellationToken).AsTask();

    public void Update(User user) => _db.Users.Update(user);

    public void Remove(User user) => _db.Users.Remove(user);

    public Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _db.Users.AnyAsync(u => u.Email == normalized && (excludeId == null || u.Id != excludeId), cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _db.SaveChangesAsync(cancellationToken);
}
