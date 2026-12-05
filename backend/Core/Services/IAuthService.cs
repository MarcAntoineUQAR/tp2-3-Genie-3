using backend.Models;

namespace backend.Core.Services;

public record RegisterCommand(
    string Name,
    string Email,
    string Password,
    string Phone
);

public interface IAuthService
{
    /// <exception cref="Exceptions.DuplicateEmailException">The email is already used.</exception>
    Task<Compte> RegisterAsync(RegisterCommand command, CancellationToken ct = default);

    /// <exception cref="Exceptions.InvalidCredentialsException">Unknown email or wrong password.</exception>
    Task<Compte> LoginAsync(string email, string password, CancellationToken ct = default);
}
