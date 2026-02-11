using AutoMapper;
using Project.Application.Abstractions.Messaging;
using Project.Application.Abstractions.Repositories;
using Project.Application.Abstractions.Authentication;
using Project.Application.Features.Cart.Dtos;
using Project.Domain.Responses;


namespace Project.Application.Features.Cart.Commands.Create;

public class CreateCartCommandHandler(IMapper mapper, IRepository<Domain.Models.Cart.Cart> cartrepository, IUserRepository userRepository) : ICommandHandler<CreateCartCommand,Guid>
{
    public async Task<Response<Guid>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId);
        if (user == null)
            return Response<Guid>.NotFound("User not found.");
        var cart = mapper.Map<Domain.Models.Cart.Cart>(request);
        await cartrepository.AddAsync(cart, cancellationToken);
        return  Response<Guid>.Created(cart.Id);

        
    }
}