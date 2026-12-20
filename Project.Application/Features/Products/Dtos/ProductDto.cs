namespace Project.Application.Features.Products.Dtos;

public record ProductDto(
    Guid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    decimal Price,
    int StockQuantity,
    Guid CategoryId);
