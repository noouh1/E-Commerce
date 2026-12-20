using Project.Application.Abstractions.Messaging;
using Project.Application.Features.Orders.Dtos;

namespace Project.Application.Features.Orders.Commands.Place;

/// <summary>
/// Turns the authenticated user's cart into an order. Every price comes from the server: the
/// line's unit price is the one the cart was given, and stock is checked and taken in one
/// transaction, so a cart either becomes an order whole or not at all.
/// </summary>
public record PlaceOrderCommand(Guid CartId) : ICommand<OrderDto>;
