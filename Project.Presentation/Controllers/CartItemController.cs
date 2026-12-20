using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Features.CartItem.Commands.Add;
using Project.Application.Features.CartItem.Commands.Delete;
using Project.Application.Features.CartItem.Commands.Update;
using Project.Application.Features.CartItem.Queries.GetAll;
using Project.Domain.Routes.BaseRouter;

namespace Project.Presentation.Controllers;

[Authorize]
public class CartItemController : BaseController
{
    [HttpPost(Router.CartItemRoute.Add)]
    public async Task<IActionResult> Create([FromBody] AddCartItemCommand cartItemCommand)
    {
        var result = await mediator.Send(cartItemCommand);
        return Result(result);
    }

    [HttpGet(Router.CartItemRoute.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllCartItemQuery request)
    {
        var result = await mediator.Send(request);
        return Result(result);
    }

    [HttpPut(Router.CartItemRoute.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCartItemCommand cartItemCommand)
    {
        var result = await mediator.Send(cartItemCommand with { ItemId = id });
        return Result(result);
    }

    [HttpDelete(Router.CartItemRoute.Delete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await mediator.Send(new DeleteCartItemCommand(id));
        return Result(result);
    }
}
