using System.Security.Cryptography;
using System.Text;

namespace Shared.Helper
{
    public static class PassHasher
    {
        public static string HashSHA256(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
