using Microsoft.AspNetCore.Identity;

namespace Voltix.Services
{
    public static class PasswordHelper
    {
        private static readonly PasswordHasher<object> Hasher = new();
        private static readonly object HashUser = new();

        public static string Hash(string password) =>
            Hasher.HashPassword(HashUser, password);

        public static bool Verify(string? storedHash, string password)
        {
            if (!IsHashed(storedHash)) return false;
            var result = Hasher.VerifyHashedPassword(HashUser, storedHash!, password);
            return result != PasswordVerificationResult.Failed;
        }

        public static bool IsHashed(string? value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            try
            {
                var bytes = Convert.FromBase64String(value);
                return bytes.Length >= 13 && bytes[0] == 0x01;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
