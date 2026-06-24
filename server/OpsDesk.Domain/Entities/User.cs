using OpsDesk.Domain.Enums;

namespace OpsDesk.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
}
