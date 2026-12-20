using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Features.Cart.Commands.Create;
using Project.Application.Features.Cart.Commands.Delete;
using Project.Application.Features.Cart.Queries.GetAll;
using Project.Application.Features.Cart.Queries.GetById;
using Project.Domain.Routes.BaseRouter;

namespace Project.Presentation.Controllers;

[Authorize]
public class CartController : BaseController
{
    [HttpPost(Router.CartRouter.Add)]
    public async Task<IActionResult> Create()
    {
        var result = await mediator.Send(new CreateCartCommand());
        return Result(result);
    }

    [HttpGet(Router.CartRouter.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCartQuery request)
    {
        var result = await mediator.Send(request);
        return Result(result);
    }

    [HttpGet(Router.CartRouter.GetById)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await mediator.Send(new GetCartByIdQuery(id));
        return Result(result);
    }

    [HttpDelete(Router.CartRouter.Delete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteCartCommand(id));
        return Result(result);
    }
}
