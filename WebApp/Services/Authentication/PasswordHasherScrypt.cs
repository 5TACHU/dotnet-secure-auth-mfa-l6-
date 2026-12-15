using Scrypt;

namespace WebApp.Services.Authentication
{
    public class PasswordHasherScrypt(IConfiguration config) : IPasswordHasher
    {
        private readonly string _pepper = config["Security:PasswordPepper"]
            ?? throw new InvalidOperationException("Missing PasswordPepper in configuration");
        private readonly ScryptEncoder _encoder = new(iterationCount: 16384, blockSize: 8, threadCount: 1);

        public string Hash(string password)
        {
            return _encoder.Encode(password + _pepper);
        }

        public bool Verify(string password, string storedHash)
        {
            return _encoder.Compare(password + _pepper, storedHash);
        }
    }
}
