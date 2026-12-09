using backend.Models;

namespace backend.Core.Interfaces
{
    public record ProductFilter(string? Search, decimal? MinPrice, decimal? MaxPrice);

    public interface IProductRepository
    {
        Task<IReadOnlyList<Produit>> GetAllWithFilterAsync(ProductFilter filter, CancellationToken ct = default);
        Task<Produit?> GetProductById(int id, CancellationToken ct = default);
    }
}
