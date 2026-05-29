namespace Server.Domain.Models;

public class AuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public User CreatedBy { get; set; } = null!;
    public DateTime UpdatedAt { get; set; }
    public User UpdatedBy { get; set; } = null!;
}