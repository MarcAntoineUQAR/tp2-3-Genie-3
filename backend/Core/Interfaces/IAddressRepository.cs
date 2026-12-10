using backend.Models;

namespace backend.Core.Interfaces;

public interface IAddressRepository
{
    Task<Adresse?> GetByIdAsync(
        int id,
        CancellationToken ct = default);

    Task AddAsync(
        Adresse address,
        CancellationToken ct = default);

    Task<int> UpdateAsync(
            Adresse address,
            CancellationToken ct = default);

    Task<int> DeleteAsync(
            Adresse address,
            CancellationToken ct = default);

    Task<List<Adresse>> GetByAccountIdAsync(
        int accountId,
        CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}