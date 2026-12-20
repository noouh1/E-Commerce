using System.Net;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Project.Domain.Responses;

namespace Project.Presentation.Controllers
{
    [ApiController]
    public class BaseController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator mediator => _mediator ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

        protected IActionResult Result<TResponse>(Response<TResponse> response)
        {
            switch (response.StatusCode)
            {
                case HttpStatusCode.OK:
                    return new OkObjectResult(response);
                case HttpStatusCode.Created:
                    return new CreatedResult(string.Empty, response);
                case HttpStatusCode.Unauthorized:
                    return new UnauthorizedObjectResult(response);
                case HttpStatusCode.Forbidden:
                    return new ObjectResult(response) { StatusCode = (int)HttpStatusCode.Forbidden };
                case HttpStatusCode.BadRequest:
                    return new BadRequestObjectResult(response);
                case HttpStatusCode.NotFound:
                    return new NotFoundObjectResult(response);
                case HttpStatusCode.Accepted:
                    return new AcceptedResult(string.Empty, response);
                case HttpStatusCode.UnprocessableEntity:
                    return new UnprocessableEntityObjectResult(response);
                case HttpStatusCode.UnsupportedMediaType:
                    var unsupportedMediaTypeResult = new BadRequestObjectResult(response);
                    unsupportedMediaTypeResult.StatusCode = (int)HttpStatusCode.UnsupportedMediaType;
                    return unsupportedMediaTypeResult;
                default:
                    return new BadRequestObjectResult(response);
            }
        }
    }
}
