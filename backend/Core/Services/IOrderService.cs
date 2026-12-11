using backend.Models;

namespace backend.Core.Services;

public interface IOrderService
{
    Task<List<Commande>> GetOrdersAsync(int accountId, CancellationToken ct = default);

    Task UpdateStatusAsync(int orderId, StatutCommande status, CancellationToken ct = default);
}