using Project.Application.Abstractions.Authentication;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Domain.Responses;

namespace Project.Application.Features.Cart.Commands.Create;

public class CreateCartCommandHandler(
    IRepository<Domain.Models.Cart.Cart> cartRepository,
    IUserRepository userRepository,
    ICurrentUser currentUser)
    : ICommandHandler<CreateCartCommand, Guid>
{
    public async Task<Response<Guid>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        if (userId is null)
        {
            return Response<Guid>.Unauthorized("Authentication is required.");
        }

        var user = await userRepository.GetByIdAsync(userId.Value);
        if (user is null)
        {
            return Response<Guid>.NotFound("User not found.");
        }

        var cart = new Domain.Models.Cart.Cart { UserId = userId.Value };

        await cartRepository.AddAsync(cart, cancellationToken);

        return Response<Guid>.Created(cart.Id);
    }
}
