using Domain.Identities;
using Microsoft.EntityFrameworkCore;
using Project.Infrastructure.Data;
using System;
using Project.Application.Abstractions.Authentication;
using Project.Domain.Identities.Entities;
using Project.Infrastructure.Data;

namespace Project.Infrastructure.Authentication
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context) => _context = context;

        public async Task<User?> GetByEmailAsync(string email) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(Guid id) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
}
