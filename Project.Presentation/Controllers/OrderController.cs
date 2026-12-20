using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Features.Orders.Commands.Place;
using Project.Application.Features.Orders.Queries.GetAll;
using Project.Application.Features.Orders.Queries.GetById;
using Project.Domain.Routes.BaseRouter;

namespace Project.Presentation.Controllers;

[Authorize]
public class OrderController : BaseController
{
    [HttpPost(Router.OrderRouter.Add)]
    public async Task<IActionResult> Place([FromBody] PlaceOrderCommand command)
    {
        var result = await mediator.Send(command);
        return Result(result);
    }

    [HttpGet(Router.OrderRouter.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllOrdersQuery request)
    {
        var result = await mediator.Send(request);
        return Result(result);
    }

    [HttpGet(Router.OrderRouter.GetById)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetOrderByIdQuery(id));
        return Result(result);
    }
}
