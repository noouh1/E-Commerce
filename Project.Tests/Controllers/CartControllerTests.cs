using System.Net;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Project.Application.Features.Cart.Dtos;
using Project.Application.Features.Cart.Queries.GetById;
using Project.Domain.Responses;
using Project.Presentation.Controllers;

namespace Project.Tests.Controllers;

public class CartControllerTests
{
    private static CartController CreateController(Mock<IMediator> mediatorMock)
    {
        var services = new ServiceCollection()
            .AddSingleton(mediatorMock.Object)
            .BuildServiceProvider();

        return new CartController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { RequestServices = services }
            }
        };
    }

    private static CartDto EmptyCart(Guid cartId) =>
        new(cartId, Guid.NewGuid(), Array.Empty<Project.Application.Features.CartItem.Dtos.CartItemDto>(), 0m);

    [Fact]
    public async Task GetById_SendsGetCartByIdQuery_WithTheRequestedId()
    {
        // Regression: GetById used to ignore its id parameter and send GetAllCartQuery,
        // so GET /api/cart/{id} returned every cart instead of the requested one.
        var cartId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<GetCartByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<CartDto>.Success(EmptyCart(cartId)));
        var controller = CreateController(mediator);

        await controller.GetById(cartId);

        mediator.Verify(
            m => m.Send(
                It.Is<GetCartByIdQuery>(q => q.id == cartId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenCartExists()
    {
        var cartId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.Is<GetCartByIdQuery>(q => q.id == cartId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<CartDto>.Success(EmptyCart(cartId)));
        var controller = CreateController(mediator);

        var result = await controller.GetById(cartId);

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<Response<CartDto>>(ok.Value);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(cartId, response.Data!.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenCartDoesNotExist()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<GetCartByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<CartDto>.NotFound("Cart not found."));
        var controller = CreateController(mediator);

        var result = await controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundObjectResult>(result);
    }
}
