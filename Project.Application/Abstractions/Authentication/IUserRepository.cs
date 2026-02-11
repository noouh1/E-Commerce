using Domain.Identities;
using Project.Domain.Identities.Entities;

namespace Project.Application.Abstractions.Authentication
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> CreateAsync(User user);
        Task<User?> GetByIdAsync(Guid id);
    }
}
