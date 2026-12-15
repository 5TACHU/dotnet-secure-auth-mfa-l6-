using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace WebApp.Services.Authentication
{
    public class PasswordHasherArgon2(IConfiguration config) : IPasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int MemorySizeKib = 19456;
        private const int Iterations = 2;
        private const int Parallelism = 1;

        private readonly byte[] _pepper = Encoding.UTF8.GetBytes(
            config["Security:PasswordPepper"]
            ?? throw new InvalidOperationException("Missing PasswordPepper in configuration"));

        public string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = ComputeHash(password, salt);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public bool Verify(string password, string storedHash)
        {
            var parts = storedHash.Split('.');
            if (parts.Length != 2)
                return false;

            var salt = Convert.FromBase64String(parts[0]);
            var storedBytes = Convert.FromBase64String(parts[1]);
            var computedBytes = ComputeHash(password, salt);

            return CryptographicOperations.FixedTimeEquals(storedBytes, computedBytes);
        }

        private byte[] ComputeHash(string password, byte[] salt)
        {
            using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                KnownSecret = _pepper,
                MemorySize = MemorySizeKib,
                Iterations = Iterations,
                DegreeOfParallelism = Parallelism
            };
            return argon2.GetBytes(HashSize);
        }
    }
}
