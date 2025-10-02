using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.Users.Contracts
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    }
}
