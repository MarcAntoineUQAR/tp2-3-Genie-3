using backend.Models;

public record GetProductCommand(
    string? search,
    decimal? minPrice,
    decimal? maxPrice
);

public interface IProductService
{
    Task<IEnumerable<Produit>> GetProductsAsync(GetProductCommand command, CancellationToken ct = default);
    Task<Produit?> GetProductByIdAsync(int id, CancellationToken ct = default);
}