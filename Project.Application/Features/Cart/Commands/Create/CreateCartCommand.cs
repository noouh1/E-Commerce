using Project.Application.Abstractions.Messaging;

namespace Project.Application.Features.Cart.Commands.Create;

/// <summary>
/// Creates a cart for the authenticated user. The owner comes from the access token,
/// never from the request body.
/// </summary>
public record CreateCartCommand : ICommand<Guid>;
