using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class OrderService(IOrderRepository orders) : IOrderService
{
    public Task<List<Commande>> GetOrdersAsync(int accountId, CancellationToken ct = default) =>
        orders.GetByAccountAsync(accountId, ct);

    public async Task UpdateStatusAsync(int orderId, StatutCommande status, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct);

        if (order is null)
        {
            throw new Exception("Commande introuvable");
        }

        order.Statut = status;

        if (status == StatutCommande.Expediee || status == StatutCommande.Livree)
        {
            order.NumeroSuivi = GenerateTrackingNumber();

            order.DateLivraison = DateTime.Today.AddDays(Random.Shared.Next(2, 8));
        }

        await orders.SaveChangesAsync(ct);
    }

    private static string GenerateTrackingNumber()
    {
        return Random.Shared
            .NextInt64(1000000000, 9999999999)
            .ToString();
    }
}