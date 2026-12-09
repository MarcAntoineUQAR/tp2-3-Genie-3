using backend.Models;

namespace backend.Core.Interfaces;

public interface IAccountRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<Compte?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task AddAsync(Compte account, CancellationToken ct = default);
    Task<Compte> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> UpdateAsync(Compte account, CancellationToken ct = default);
}