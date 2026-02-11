using Project.Application.Abstractions.Authentication;
using Project.Application.Features.Authentication.Commands;
using Project.Infrastructure.Authentication;
using Project.Presentation.Infrastructure;

namespace Project.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
