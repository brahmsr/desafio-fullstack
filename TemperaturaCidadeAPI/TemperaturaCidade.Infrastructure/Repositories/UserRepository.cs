using Microsoft.EntityFrameworkCore;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Infrastructure.Persistence;

namespace TemperaturaCidade.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
            => _context.Users
                .FirstOrDefaultAsync(u => u.Email == email.ToLowerInvariant().Trim(), ct);

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
        }
    }
}
