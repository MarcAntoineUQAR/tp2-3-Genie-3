using backend.Models;

namespace backend.Core.Services;

public record CartSummary(Panier Cart, decimal Subtotal, decimal Taxes, decimal Total);

public interface ICartService
{
    Task<CartSummary> GetCartAsync(int accountId, CancellationToken ct = default);
    Task<CartSummary> AddProductAsync(int accountId, int productId, int quantity, CancellationToken ct = default);
    Task<CartSummary> UpdateQuantityAsync(int accountId, int productId, int quantity, CancellationToken ct = default);
    Task<CartSummary> RemoveProductAsync(int accountId, int productId, CancellationToken ct = default);
    Task<CartSummary> ClearAsync(int accountId, CancellationToken ct = default);
}