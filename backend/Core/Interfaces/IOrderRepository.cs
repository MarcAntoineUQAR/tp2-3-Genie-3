using backend.Models;

namespace backend.Core.Interfaces;

public interface IOrderRepository
{
    Task<List<Commande>> GetByAccountAsync(int accountId, CancellationToken ct = default);

    Task<Commande?> GetByIdAsync(int id, CancellationToken ct = default);

    Task AddAsync(Commande order, CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}