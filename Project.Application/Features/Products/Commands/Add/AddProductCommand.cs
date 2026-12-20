using Project.Application.Abstractions.Messaging;

namespace Project.Application.Features.Products.Commands.Add;

public record AddProductCommand(
    string Name,
    string? Description,
    string? ImageUrl,
    decimal Price,
    int StockQuantity,
    Guid CategoryId) : ICommand<Guid>;
