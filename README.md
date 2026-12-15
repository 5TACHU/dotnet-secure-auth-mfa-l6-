# Bezpieczne zarządzanie hasłami i MFA w ASP.NET Core (.NET 10)

Projekt zrealizowany w ramach laboratorium z mechanizmów bezpieczeństwa komputerowego. Zawiera porównanie wydajności oraz bezpieczeństwa algorytmów funkcji skrótu, a także kompletną implementację uwierzytelniania użytkowników z obsługą MFA, kodów zapasowych i ochrony przed atakami brute-force.

## Struktura rozwiązania
* **`HashDemo`** – aplikacja konsolowa (.NET 10) demonstrująca generowanie kryptograficznie bezpiecznej soli i pieprzu (`RandomNumberGenerator`), porównanie skrótów w stałym czasie (`FixedTimeEquals`) oraz benchmark wydajności (`Stopwatch`) dla algorytmów:
  * `SHA-256` (z solą i pieprzem)
  * `bcrypt` (z konfigurowalnym `workFactor`)
  * `scrypt` (memory-hard)
  * `Argon2id` (parametry zalecane przez OWASP: 19 MiB RAM, 2 iteracje, 1 wątek, `KnownSecret`)
* **`WebApp`** – aplikacja internetowa ASP.NET Core Razor Pages (.NET 10) z bazą danych SQLite (Entity Framework Core):
  * Rejestracja i logowanie użytkowników z walidacją danych wejściowych (DTO + DataAnnotations)
  * Bezpieczne przechowywanie haseł z użyciem `scrypt` / `Argon2id` oraz pieprzu przechowywanego w *User Secrets*
  * Uwierzytelnianie wieloskładnikowe (MFA / TOTP) z generowaniem kodów QR (`Otp.NET` + `QRCoder`) dla aplikacji Google Authenticator
  * Jednorazowe kody zapasowe (generowanie, haszowanie, weryfikacja i unieważnianie)
  * Ochrona przed atakami *brute-force* (czasowa blokada konta po 5 nieudanych próbach logowania)

## Wymagania i uruchomienie
1. **Wymagania:** .NET 10.0 SDK oraz narzędzie `dotnet-ef`.
2. **Konfiguracja sekretów (`User Secrets`):**
   W katalogu projektu `WebApp` zainicjuj sekrety i ustaw klucz pieprzu oraz połączenie z bazą SQLite:
   ```
   cd WebApp
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:Default" "Data Source=app.db"
   dotnet user-secrets set "Security:PasswordPepper" "TWOJ_LOSOWY_PIEPRZ_BASE64"
3. **Utworzenie bazy danych:
   ```
   dotnet ef database update
5. **Uruchomienie aplikacji:
  ```
  dotnet run
