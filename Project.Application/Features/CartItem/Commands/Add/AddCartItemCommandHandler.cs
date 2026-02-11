using AutoMapper;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Models;
using Project.Domain.Models.CartItem;
using Project.Domain.Responses;

namespace Project.Application.Features.CartItem.Commands.Add;

public class AddCartItemCommandHandler(IMapper mapper, IRepository<Domain.Models.CartItem.CartItem> itemrepository) : ICommandHandler<AddCartItemCommand, string>
{
    public async Task<Response<string>> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var item = mapper.Map<Domain.Models.CartItem.CartItem>(request);
        // Ensure unit price is used from the request and calculate total price
        item.UnitPrice = request.UnitPrice;
        item.TotalPrice = request.UnitPrice * request.Quantity;

        await itemrepository.AddAsync(item, cancellationToken);
        // Return the created cart item id as string
        return Response<string>.Success(item.Id.ToString());
    }
}