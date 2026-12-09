using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class AccountService(IAccountRepository accounts) : IAccountService
{
    public Task<Compte> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return accounts.GetByIdAsync(id, ct);
    }

    public async Task<Compte> EditAccount(int id, EditAccountRequest request, CancellationToken ct = default)
    {
        var account = await accounts.GetByIdAsync(id, ct);

        account.Nom = request.Name.Trim();

        var normalizedEmail =
            request.Email.Trim().ToLowerInvariant();

        var existingAccount =
            await accounts.GetByEmailAsync(normalizedEmail, ct);

        if (existingAccount is not null &&
            existingAccount.Id != id)
        {
            throw new DuplicateEmailException(normalizedEmail);
        }

        account.Courriel = normalizedEmail;
        account.Telephone = request.Phone.Trim();

        await accounts.UpdateAsync(account, ct);

        return account;
    }
}