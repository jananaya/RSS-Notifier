using Co.Edu.Unimagdalena.RSS.Application.Users.Contracts;
using System.Security.Cryptography;
using System.Text;

namespace Co.Edu.Unimagdalena.RSS.Infrastructure.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        public string GetHash(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hashBytes);
        }

        public bool VerifyHash(string password, string hash)
        {
            var computedHash = GetHash(password);
            return StringComparer.OrdinalIgnoreCase.Equals(computedHash, hash);
        }
    }
}
