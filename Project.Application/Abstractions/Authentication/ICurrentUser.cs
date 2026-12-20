namespace Project.Application.Abstractions.Authentication;

/// <summary>
/// The authenticated user behind the current request. Implemented in the Presentation layer
/// on top of <see cref="Microsoft.AspNetCore.Http.HttpContext"/>.
/// </summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Email { get; }
    bool IsAuthenticated { get; }
}
