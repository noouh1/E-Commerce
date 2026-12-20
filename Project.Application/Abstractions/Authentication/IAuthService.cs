using Project.Application.Features.Authentication.Dtos;

namespace Project.Application.Abstractions.Authentication
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> LoginAsync(LoginRequestDto request);
        Task<AuthResponseDto?> RegisterAsync(RegisterRequestDto request);
    }
}
