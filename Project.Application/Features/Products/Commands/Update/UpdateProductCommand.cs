using Project.Application.Abstractions.Messaging;

namespace Project.Application.Features.Products.Commands.Update;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    decimal Price,
    int StockQuantity,
    Guid CategoryId) : ICommand<Guid>;
