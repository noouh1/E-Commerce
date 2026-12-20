using Project.Application.Abstractions.Messaging;

namespace Project.Application.Features.CartItem.Commands.Update;

public record UpdateCartItemCommand(Guid ItemId, int Quantity) : ICommand<Guid>;
