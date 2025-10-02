using Co.Edu.Unimagdalena.RSS.Domain.Users.Entities;

namespace Co.Edu.Unimagdalena.RSS.Application.Users.Contracts
{
    public interface ITokenProvider
    {
        string IssueToken(User user);
    }
}
