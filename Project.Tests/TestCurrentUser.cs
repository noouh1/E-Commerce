using Project.Application.Abstractions.Authentication;

namespace Project.Tests;

internal sealed class TestCurrentUser : ICurrentUser
{
    public TestCurrentUser(Guid? userId, string? email = null)
    {
        UserId = userId;
        Email = email;
    }

    public Guid? UserId { get; }
    public string? Email { get; }
    public bool IsAuthenticated => UserId.HasValue;
}
