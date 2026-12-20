using AutoMapper;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Models.Products;
using Project.Domain.Responses;

namespace Project.Application.Features.Products.Commands.Add;

public class AddProductCommandHandler(IMapper mapper, IRepository<Product> productRepository)
    : ICommandHandler<AddProductCommand, Guid>
{
    public async Task<Response<Guid>> Handle(AddProductCommand request, CancellationToken cancellationToken)
    {
        var product = mapper.Map<Product>(request);

        await productRepository.AddAsync(product, cancellationToken);

        return Response<Guid>.Created(product.Id);
    }
}
