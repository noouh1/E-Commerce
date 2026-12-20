using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Abstractions.Authentication;
using Project.Application.Features.Authentication.Dtos;
using Project.Domain.Routes.BaseRouter;

namespace Project.Presentation.Controllers;

[AllowAnonymous]
[Route(Router.AuthRouter.Prefix)]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request);
        return result == null ? Unauthorized(new { message = "Invalid credentials" }) : Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(request);
        return result == null ? BadRequest(new { message = "Email is already registered" }) : Ok(result);
    }
}
