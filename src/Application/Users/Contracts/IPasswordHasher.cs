namespace Co.Edu.Unimagdalena.RSS.Application.Users.Contracts
{
    public interface IPasswordHasher
    {
        string GetHash(string password);
        bool VerifyHash(string password, string hash);
    }
}
