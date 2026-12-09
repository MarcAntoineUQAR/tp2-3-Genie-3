using backend.Models;

namespace backend.Core.Interfaces;

public interface ICartRepository
{
    Task<Panier> GetOrCreateByAccountAsync(int accountId, CancellationToken ct = default);
    Task<Produit?> GetProductAsync(int productId, CancellationToken ct = default);
    Task<List<Taxe>> GetTaxesAsync(CancellationToken ct = default);
    Task SaveAsync(CancellationToken ct = default);
}