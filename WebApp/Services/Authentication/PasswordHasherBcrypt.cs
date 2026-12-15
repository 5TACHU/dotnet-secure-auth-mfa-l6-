using Microsoft.AspNetCore.Identity;
using System.Reflection.Metadata;
using System.Security.Cryptography;

namespace WebApp.Services.Authentication
{
    public class PasswordHasherBcrypt(IConfiguration config, int workFactor = 12) : IPasswordHasher
    {
        private readonly string _pepper = config["Security:PasswordPepper"]
            ?? throw new InvalidOperationException("Missing PasswordPepper in configuration");
        private readonly int _workFactor = workFactor;
        //workFactor(czynnik kosztu) określa liczbę rund haszowania, im większa wartość tym dłuższy czas generow
        //wartość domyślna 12 (2^12 = 4096 rund) jest słusznie dobrana dla współczesnej aplikacji webowej
        //na standardowym procesorze pojedynczy skrót generowany jest w czasie ok. 200–350 ms, co stanowi dobry kompromis
        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password + _pepper, _workFactor);
        }

        public bool Verify(string password, string storedHash)
        {
            return BCrypt.Net.BCrypt.Verify(password + _pepper, storedHash);
        }
    }
}
