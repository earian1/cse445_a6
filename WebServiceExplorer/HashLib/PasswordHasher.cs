using System;
using System.Security.Cryptography;

namespace HashLib
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        // Creates a new random 16-byte salt from RNGCryptoServiceProvider, no parameters, returns the salt as Base64 (string).
        public static string GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            return Convert.ToBase64String(salt);
        }

        // Hashes password (string) with the Base64 salt (string) using PBKDF2-SHA256, 10000 iterations, returns the 32-byte hash as Base64 (string).
        public static string HashPassword(string password, string salt)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password must not be null or empty.", "password");
            if (string.IsNullOrEmpty(salt))
                throw new ArgumentException("Salt must not be null or empty.", "salt");

            byte[] saltBytes;
            try
            {
                saltBytes = Convert.FromBase64String(salt);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Salt must be a Base64 string.", "salt");
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(HashSize));
            }
        }

        // Recomputes the hash of password (string) with salt (string) and compares it to storedHash (string) in constant time, returns true on a match (bool).
        public static bool VerifyPassword(string password, string salt, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash))
                throw new ArgumentException("Stored hash must not be null or empty.", "storedHash");

            byte[] computed = Convert.FromBase64String(HashPassword(password, salt));
            byte[] expected;
            try
            {
                expected = Convert.FromBase64String(storedHash);
            }
            catch (FormatException)
            {
                return false;
            }

            int diff = computed.Length ^ expected.Length;
            for (int i = 0; i < computed.Length && i < expected.Length; i++)
                diff |= computed[i] ^ expected[i];
            return diff == 0;
        }
    }
}
