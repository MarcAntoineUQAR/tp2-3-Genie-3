using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class AccountService(IAccountRepository accounts) : IAccountService
{
    public Task<Compte> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return accounts.GetByIdAsync(id, ct);
    }
}