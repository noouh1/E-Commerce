using Project.Application.Abstractions.Messaging;

namespace Project.Application.Features.CartItem.Commands.Add;

/// <summary>
/// Adds a product to a cart. The unit price is taken from the product, never from the client.
/// </summary>
public record AddCartItemCommand(Guid CartId, Guid ProductId, int Quantity) : ICommand<Guid>;
