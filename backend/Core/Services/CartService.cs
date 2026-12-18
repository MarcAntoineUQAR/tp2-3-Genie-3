using backend.Core.Interfaces;
using backend.Models;

namespace backend.Core.Services;

public class ProductNotFoundException(int productId)
    : Exception($"Product '{productId}' was not found.");

public class ProductUnavailableException(int productId)
    : Exception($"Product '{productId}' is not available.");

public class CartItemNotFoundException(int productId)
    : Exception($"Product '{productId}' is not in the cart.");

public class NotEnoughProductException()
    : Exception($"Quantity requested is bigger than stock");

public class CartService(ICartRepository carts) : ICartService
{
    public async Task<CartSummary> GetCartAsync(int accountId, CancellationToken ct = default)
    {
        var cart = await carts.GetOrCreateByAccountAsync(accountId, ct);
        return await CalculateAsync(cart, ct);
    }

    public async Task<CartSummary> AddProductAsync(int accountId, int productId, int quantity, CancellationToken ct = default)
    {
        var product = await carts.GetProductAsync(productId, ct)
            ?? throw new ProductNotFoundException(productId);

        if (!product.IsAvailable)
            throw new ProductUnavailableException(productId);

        var cart = await carts.GetOrCreateByAccountAsync(accountId, ct);
        var line = cart.ProduitDansPaniers.FirstOrDefault(l => l.ProduitId == productId);

        if (line is null)
            cart.ProduitDansPaniers.Add(new ProduitDansPanier { Produit = product, Quantite = quantity });
        else
            line.Quantite += quantity;

        if (line?.Quantite > product.Quantite)
            throw new NotEnoughProductException();

        return await SaveAsync(cart, ct);
    }

    public async Task<CartSummary> UpdateQuantityAsync(int accountId, int productId, int quantity, CancellationToken ct = default)
    {
        var product = await carts.GetProductAsync(productId, ct)
            ?? throw new ProductNotFoundException(productId);

        var cart = await carts.GetOrCreateByAccountAsync(accountId, ct);
        var line = FindLine(cart, productId);
        line.Quantite = quantity;

        if (line?.Quantite > product.Quantite)
            throw new NotEnoughProductException();

        return await SaveAsync(cart, ct);
    }

    public async Task<CartSummary> RemoveProductAsync(int accountId, int productId, CancellationToken ct = default)
    {
        var cart = await carts.GetOrCreateByAccountAsync(accountId, ct);
        cart.ProduitDansPaniers.Remove(FindLine(cart, productId));
        return await SaveAsync(cart, ct);
    }

    public async Task<CartSummary> ClearAsync(int accountId, CancellationToken ct = default)
    {
        var cart = await carts.GetOrCreateByAccountAsync(accountId, ct);
        cart.ProduitDansPaniers.Clear();
        return await SaveAsync(cart, ct);
    }

    private static ProduitDansPanier FindLine(Panier cart, int productId) =>
        cart.ProduitDansPaniers.FirstOrDefault(l => l.ProduitId == productId)
            ?? throw new CartItemNotFoundException(productId);

    private async Task<CartSummary> SaveAsync(Panier cart, CancellationToken ct)
    {
        var summary = await CalculateAsync(cart, ct);
        await carts.SaveAsync(ct);
        return summary;
    }

    private async Task<CartSummary> CalculateAsync(Panier cart, CancellationToken ct)
    {
        foreach (var line in cart.ProduitDansPaniers)
            line.SousTotal = line.Produit.Prix * line.Quantite;

        var subtotal = cart.ProduitDansPaniers.Sum(l => l.SousTotal);
        var taxes = (await carts.GetTaxesAsync(ct))
            .Sum(t => Math.Round(subtotal * (decimal)t.Taux, 2, MidpointRounding.AwayFromZero));

        cart.SousTotalPanier = subtotal;
        cart.TotalPanier = subtotal + taxes;

        return new CartSummary(cart, subtotal, taxes, subtotal + taxes);
    }
}