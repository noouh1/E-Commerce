using Domain.Identities.Enums;
using Project.Domain.Identities.Entities;
using Project.Domain.Models.Base;

namespace Project.Domain.Identities.Entities;

public class UserCode : Entity
{
    public Guid UserId { get; set; }
    public string Code { get; set; } = null!;
    public string Token { get; set; } = null!;

    public int ExpiresIn { get; set; }
    public CodePurpose Purpose { get; set; }

    public CodeUsageType? UsageType { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
}
