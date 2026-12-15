using HashDemo;
using Microsoft.Extensions.Configuration;
using WebApp.Services.Authentication;

using System.Diagnostics;

/*
// Zadanie 6.1
var pepper = PepperAndSaltGenerator.GeneratePepper();
var salt = PepperAndSaltGenerator.GenerateSalt();

Console.WriteLine($"Pepper: {pepper}");
Console.WriteLine($"Salt:   {salt}");

var shaHasher = new Sha256Hasher();
var hash = shaHasher.Hash("Haslo12356!", salt, pepper);
Console.WriteLine($"SHA-256 Hash: {hash}");
Console.WriteLine($"Verify (poprawne): {shaHasher.Verify("Haslo12356!", hash, salt, pepper)}");
Console.WriteLine($"Verify (błędne):   {shaHasher.Verify("ZleHaslo", hash, salt, pepper)}");
Console.WriteLine();

// Zadanie 6.2
//symulacja konfiguracji inMemoryConfig
var memoryConfig = new Dictionary<string, string?>
{
 { "Security:PasswordPepper", pepper }
};
var inMemoryConfig = new ConfigurationBuilder()
 .AddInMemoryCollection(memoryConfig)
 .Build();
var retrievedPepper = inMemoryConfig["Security:PasswordPepper"];
Console.WriteLine($"Retrieved Pepper: {retrievedPepper}");
Console.WriteLine();
var bcryptHasher = new PasswordHasherBcrypt(inMemoryConfig);
var bcHash = bcryptHasher.Hash("Haslo12356!");
Console.WriteLine($"bcrypt Hash: {bcHash}");
Console.WriteLine($"bcrypt Verify poprawne: {bcryptHasher.Verify("Haslo12356!", bcHash)}");
Console.WriteLine($"bcrypt Verify błędne:   {bcryptHasher.Verify("InneHaslo!", bcHash)}");
Console.WriteLine();

//Zadanie 6.3
var scryptHasher = new PasswordHasherScrypt(inMemoryConfig);
var scHash = scryptHasher.Hash("Haslo12356!");
Console.WriteLine($"Scrypt Hash: {scHash}");
Console.WriteLine($"Scrypt Verify poprawne: {scryptHasher.Verify("Haslo12356!", scHash)}");
Console.WriteLine($"Scrypt Verify błędne:   {scryptHasher.Verify("InneHaslo!", scHash)}");
*/

//Zadanie 6.4
var pepper = PepperAndSaltGenerator.GeneratePepper();
var salt = PepperAndSaltGenerator.GenerateSalt();
const string password = "HasloTestowe2026!";

Console.WriteLine($"Wygenerowany Pepper:\n{pepper}\n");

var memoryConfig = new Dictionary<string, string?> { { "Security:PasswordPepper", pepper } };
var inMemoryConfig = new ConfigurationBuilder().AddInMemoryCollection(memoryConfig).Build();

var shaHasher = new Sha256Hasher();
var bcryptHasher = new PasswordHasherBcrypt(inMemoryConfig, workFactor: 12);
var scryptHasher = new PasswordHasherScrypt(inMemoryConfig);

var sw = new Stopwatch();

//SHA-256
sw.Restart();
var shaHash = shaHasher.Hash(password, salt, pepper);
sw.Stop();
var tShaH = sw.Elapsed.TotalMilliseconds;

sw.Restart();
var okSha = shaHasher.Verify(password, shaHash, salt, pepper);
sw.Stop();
Console.WriteLine($"SHA-256 | Hash: {tShaH:F4} ms | Verify: {sw.Elapsed.TotalMilliseconds:F4} ms | Wynik: {okSha}");

//bcrypt
sw.Restart();
var bcHash = bcryptHasher.Hash(password);
sw.Stop();
var tBcH = sw.Elapsed.TotalMilliseconds;

sw.Restart();
var okBc = bcryptHasher.Verify(password, bcHash);
sw.Stop();
Console.WriteLine($"bcrypt  | Hash: {tBcH:F2} ms | Verify: {sw.Elapsed.TotalMilliseconds:F2} ms | Wynik: {okBc}");

//scrypt
sw.Restart();
var scHash = scryptHasher.Hash(password);
sw.Stop();
var tScH = sw.Elapsed.TotalMilliseconds;

sw.Restart();
var okSc = scryptHasher.Verify(password, scHash);
sw.Stop();
Console.WriteLine($"scrypt  | Hash: {tScH:F2} ms | Verify: {sw.Elapsed.TotalMilliseconds:F2} ms | Wynik: {okSc}");

// Kalibracja workFactor dla ok. 250 ms
Console.WriteLine("\n--- Kalibracja workFactor (cel: ~250 ms) ---");
for (int wf = 11; wf <= 14; wf++)
{
    var testBcrypt = new PasswordHasherBcrypt(inMemoryConfig, workFactor: wf);
    sw.Restart();
    testBcrypt.Hash(password);
    sw.Stop();
    Console.WriteLine($"workFactor = {wf} -> czas haszowania: {sw.Elapsed.TotalMilliseconds:F2} ms");
}

/*
 WNIOSKI:
    -SHA-256 jest wielokrotnie za szybki (ok. 6 ms), co pozwala atakującemu testować miliardy haseł na sekundę przy użyciu GPU
    -bcrypt (workFactor=12) wykonuje się w ok. 200-350 ms, skutecznie spowalniając ataki brute-force, ale słabo obciąża pamięć RAM i obcina wejście powyżej 72 bajtów
    -scrypt dodaje wysoki narzut na pamięć RAM (memory-hard), co chroni również przed wyspecjalizowanym sprzętem ASIC/GPU
    -Dobór workFactor: dla docelowego czasu ok. 250 ms optymalna wartość to workFactor = 12 
    -Domyślna wartość 12 jest więc odpowiednia dla współczesnych aplikacji webowych
*/



//Zadanie 6.10
var argon2Hasher = new PasswordHasherArgon2(inMemoryConfig);

sw.Restart();
var arHash = argon2Hasher.Hash(password);
sw.Stop();
var tArH = sw.Elapsed.TotalMilliseconds;

sw.Restart();
var okAr = argon2Hasher.Verify(password, arHash);
sw.Stop();
Console.WriteLine();
Console.WriteLine($"Argon2id| Hash: {tArH:F2} ms | Verify: {sw.Elapsed.TotalMilliseconds:F2} ms | Wynik: {okAr}");

/*
 Argon2id (przy parametrach OWASP: 19 MiB RAM, 2 iteracje, 1 wątek) osiąga bardzo dobrą szybkość po stronie serwera (ok. 180 ms),
 jednocześnie wymusza duże zużycie pamięci RAM (odporność na GPU/ASIC), chroni przed atakami czasowymi 
 oraz obsługuje pieprz jako dedykowany sekret (KnownSecret) bez limitu 72 bajtów znanego z bcrypt
*/

