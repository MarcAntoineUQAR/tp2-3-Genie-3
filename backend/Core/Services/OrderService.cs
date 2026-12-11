using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class OrderService(IOrderRepository orders) : IOrderService
{
    public Task<List<Commande>> GetOrdersAsync(int accountId, CancellationToken ct = default) =>
        orders.GetByAccountAsync(accountId, ct);
}