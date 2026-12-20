using System.Net;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Project.Application.Features.Orders.Commands.Place;
using Project.Application.Features.Orders.Dtos;
using Project.Application.Features.Orders.Queries.GetById;
using Project.Domain.Responses;
using Project.Presentation.Controllers;

namespace Project.Tests.Controllers;

public class OrderControllerTests
{
    private static OrderController CreateController(Mock<IMediator> mediatorMock)
    {
        var services = new ServiceCollection()
            .AddSingleton(mediatorMock.Object)
            .BuildServiceProvider();

        return new OrderController
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { RequestServices = services }
            }
        };
    }

    private static OrderDto EmptyOrder(Guid orderId) =>
        new(orderId, Guid.NewGuid(), Array.Empty<OrderItemDto>(), 0m, DateTime.UtcNow);

    [Fact]
    public async Task Place_SendsPlaceOrderCommand_WithTheCartId()
    {
        var cartId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<PlaceOrderCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<OrderDto>.Created(EmptyOrder(Guid.NewGuid())));
        var controller = CreateController(mediator);

        await controller.Place(new PlaceOrderCommand(cartId));

        mediator.Verify(
            m => m.Send(
                It.Is<PlaceOrderCommand>(c => c.CartId == cartId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Place_ReturnsCreated_WhenTheOrderIsPlaced()
    {
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<PlaceOrderCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<OrderDto>.Created(EmptyOrder(Guid.NewGuid())));
        var controller = CreateController(mediator);

        var action = await controller.Place(new PlaceOrderCommand(Guid.NewGuid()));

        var created = Assert.IsType<CreatedResult>(action);
        var response = Assert.IsType<Response<OrderDto>>(created.Value);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetById_SendsGetOrderByIdQuery_WithTheRequestedId()
    {
        var orderId = Guid.NewGuid();
        var mediator = new Mock<IMediator>();
        mediator
            .Setup(m => m.Send(It.IsAny<GetOrderByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Response<OrderDto>.Success(EmptyOrder(orderId)));
        var controller = CreateController(mediator);

        await controller.GetById(orderId);

        mediator.Verify(
            m => m.Send(
                It.Is<GetOrderByIdQuery>(q => q.id == orderId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
