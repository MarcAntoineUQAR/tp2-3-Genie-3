using backend.Models;

namespace backend.Core.Interfaces;

public interface IOrderRepository
{
    Task<List<Commande>> GetByAccountAsync(int accountId, CancellationToken ct = default);
}