using backend.Core.Interfaces;
using backend.Models;
using System.Security.Cryptography;
using System.Text;

namespace backend.Core.Services;

public class DuplicateEmailException(string email)
    : Exception($"An account already exists for '{email}'.");

public class InvalidCredentialsException()
    : Exception("Invalid email or password.");

public class AuthService(IAccountRepository accounts) : IAuthService
{
    public static string Sha256Hash(string input)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }

    public static bool VerifySha256(string input, string expectedHex)
    {
        byte[] actual = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        byte[] expected;

        try
        {
            expected = Convert.FromHexString(expectedHex);
        }
        catch (FormatException)
        {
            return false;
        }

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    public async Task<Compte> RegisterAsync(RegisterCommand command, CancellationToken ct = default)
    {
        var email = Normalize(command.Email);

        if (await accounts.EmailExistsAsync(email, ct))
            throw new DuplicateEmailException(email);

        var account = new Compte
        {
            Nom = command.Name.Trim(),
            Courriel = email,
            MotDePasse = Sha256Hash(command.Password),
            Telephone = command.Phone.Trim(),
        };

        await accounts.AddAsync(account, ct);
        return account;
    }

    public async Task<Compte> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var account = await accounts.GetByEmailAsync(Normalize(email), ct);

        // Same exception for "unknown email" and "wrong password"
        if (account is null || !VerifySha256(password, account.MotDePasse))
            throw new InvalidCredentialsException();

        return account;
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}