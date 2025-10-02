using Co.Edu.Unimagdalena.RSS.Application.Users.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UnimagdalenaRssContext _context;

        public UserRepository(UnimagdalenaRssContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
        }
    }
}
