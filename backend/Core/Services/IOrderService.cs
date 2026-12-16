using backend.Models;

namespace backend.Core.Services;

public enum DeliveryMode
{
    Standard,
    Express
}

public record CheckoutCommand(string Address, DeliveryMode DeliveryMode);

public interface IOrderService
{
    Task<List<Commande>> GetOrdersAsync(int accountId, CancellationToken ct = default);

    Task<Commande> CheckoutAsync(int accountId, CheckoutCommand command, CancellationToken ct = default);

    Task UpdateStatusAsync(int orderId, StatutCommande status, CancellationToken ct = default);
}